
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;
using System.Security.Cryptography;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public RegisterController(UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(UserRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int validCode = RandomNumberGenerator.GetInt32(100000, 1000000);

            AppUser appUser = new AppUser()
            {
                Name = model.Name,
                Surname = model.Surname,
                UserName = model.UserName,
                Email = model.Email,
                ValidCode = validCode,
                ValidCodeCreatedAt = DateTime.UtcNow, 
                ValidCodeAttempts = 0,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(appUser, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            try
            {
                await SendCodeMailAsync(appUser.Email, $"{appUser.Name} {appUser.Surname}", validCode);

            }
            catch 
            {
                await _userManager.DeleteAsync(appUser);
                ModelState.AddModelError(string.Empty, "Doğrulama e-postası gönderilemedi. Lütfen tekrar deneyin.");
                return View(model);
            }

            TempData["Email"] = appUser.Email;
            return RedirectToAction("Index", "ConfirmMail");
        }

        private async Task SendCodeMailAsync(string toEmail, string toName, int code)
        {
            var smtp = _configuration.GetSection("Smtp");
            

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtp["FromName"], smtp["Username"]));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = "Mailora E-posta Doğrulama Kodu";
            message.Body = new BodyBuilder
            {
                TextBody = $"Sisteme giriş yapabilmek için doğrulama kodunuz: {code}"
            }.ToMessageBody();

            using var client = new SmtpClient();
         
            try
            {
                await client.ConnectAsync(smtp["Host"], int.Parse(smtp["Port"]!), SecureSocketOptions.StartTls);
            }
            catch (Exception ex) { throw new Exception("BAĞLANTI aşaması: " + ex.Message); }

            try
            {
                await client.AuthenticateAsync(smtp["Username"], smtp["Password"]);
            }
            catch (Exception ex) { throw new Exception("GİRİŞ aşaması: " + ex.Message); }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}