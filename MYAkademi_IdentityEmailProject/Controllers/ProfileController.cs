using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;
using Microsoft.EntityFrameworkCore;
using MYAkademi_IdentityEmailProject.Context;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private const string UploadFolder = "/uploads/profiles/";
        private const long MaxSize = 2 * 1024 * 1024;

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly EmailContext _context;
        private readonly IWebHostEnvironment _env;

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                         EmailContext context, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var model = ToModel(user);
            await FillStatsAsync(model, user);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
           
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            
            model.Email = user.Email;
            model.UserName = user.UserName;
            model.ImageUrl = user.ImageUrl;

            string? newImageUrl = null;
            if (model.Photo != null && model.Photo.Length > 0)
            {
                var error = ValidatePhoto(model.Photo, out var ext);
                if (error != null) ModelState.AddModelError(nameof(model.Photo), error);
                else if (ModelState.IsValid) newImageUrl = await SavePhotoAsync(model.Photo, ext!);
            }

            if (!ModelState.IsValid)
            {
                await FillStatsAsync(model, user);
                return View(model);
            }

            user.Name = model.Name.Trim();
            user.Surname = model.Surname.Trim();
            user.Description = model.Description?.Trim();

            if (newImageUrl != null)
            {
                DeletePhoto(user.ImageUrl);  
                user.ImageUrl = newImageUrl;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                await FillStatsAsync(model, user);
                return View(model);
            }

            TempData["Success"] = "Profiliniz güncellendi.";
            return RedirectToAction("Index");
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await _userManager.GetUserAsync(User); 
            if (user == null) return Challenge();

            var errors = new List<string>();

            if (!ModelState.IsValid)
            {
                errors.AddRange(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            }
            else
            {
                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);   
                    TempData["PwSuccess"] = "Şifreniz başarıyla değiştirildi.";
                    return RedirectToAction("Index", null, "security");
                }
                errors.AddRange(result.Errors.Select(e => e.Description));
            }

            TempData["PwErrors"] = string.Join("|", errors);
            return RedirectToAction("Index", null, "security");
        }

        private async Task FillStatsAsync(ProfileViewModel model, AppUser user)
        {
            var email = user.Email;
            var inbox = _context.Messages.Where(m => m.ReceiverEmail == email && !m.IsTrashedByReceiver && !m.IsDraft);

            model.ReceivedCount = await inbox.CountAsync();
            model.UnreadCount = await inbox.CountAsync(m => !m.IsRead);
            model.StarredCount = await inbox.CountAsync(m => m.IsFavorite);
            model.SentCount = await _context.Messages.CountAsync(m =>
                m.SenderEmail == email && !m.IsTrashedBySender && !m.IsDraft);
        }

        private static ProfileViewModel ToModel(AppUser u) => new()
        {
            Name = u.Name ?? "",
            Surname = u.Surname ?? "",
            Description = u.Description,
            Email = u.Email,
            UserName = u.UserName,
            ImageUrl = u.ImageUrl
        };

       
        private static string? ValidatePhoto(IFormFile file, out string? ext)
        {
            ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp"))
                return "Sadece JPG, PNG veya WEBP yükleyebilirsiniz.";
            if (file.Length > MaxSize)
                return "Dosya en fazla 2 MB olabilir.";

            var head = new byte[12];
            using var s = file.OpenReadStream();
            var read = s.Read(head, 0, head.Length);
            if (read < 12) return "Geçersiz dosya.";

            var isJpg = head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF;
            var isPng = head[0] == 0x89 && head[1] == 0x50 && head[2] == 0x4E && head[3] == 0x47;
            var isWebp = head[0] == 0x52 && head[1] == 0x49 && head[2] == 0x46 && head[3] == 0x46
                      && head[8] == 0x57 && head[9] == 0x45 && head[10] == 0x42 && head[11] == 0x50;

            return (isJpg || isPng || isWebp) ? null : "Dosya içeriği geçerli bir resim değil.";
        }

        private async Task<string> SavePhotoAsync(IFormFile file, string ext)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "profiles");
            Directory.CreateDirectory(folder);

            
            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var fs = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(fs);

            return UploadFolder + fileName;
        }

        private void DeletePhoto(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith(UploadFolder)) return;
            var path = Path.Combine(_env.WebRootPath, "uploads", "profiles", Path.GetFileName(imageUrl));
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }
}