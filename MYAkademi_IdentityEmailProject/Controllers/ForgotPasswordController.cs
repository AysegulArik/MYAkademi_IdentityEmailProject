using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;
using System.Net;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    public class ForgotPasswordController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public ForgotPasswordController(UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        
        [HttpGet]
        public IActionResult Index() => View(new ForgotPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

           
            if (user != null && user.EmailConfirmed)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var link = Url.Action("ResetPassword", "ForgotPassword",
                    new { userId = user.Id, token }, Request.Scheme);

                try
                {
                    await SendResetMailAsync(user.Email!, $"{user.Name} {user.Surname}", link!);
                }
                catch
                {
                    
                }
            }

            
            ViewBag.Sent = true;
            return View(model);
        }

        
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string? userId, string? token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return View("InvalidLink");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return View("InvalidLink");

            
            var valid = await _userManager.VerifyUserTokenAsync(
                user,
                _userManager.Options.Tokens.PasswordResetTokenProvider,
                UserManager<AppUser>.ResetPasswordTokenPurpose,
                token);

            if (!valid)
                return View("InvalidLink");

            return View(new ResetPasswordViewModel { UserId = userId, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return View("InvalidLink");

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (result.Succeeded)
            {
                TempData["Success"] = "Şifreniz değiştirildi. Yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("SignIn", "Login");
            }

            
            if (result.Errors.Any(e => e.Code == "InvalidToken"))
                return View("InvalidLink");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        private async Task SendResetMailAsync(string toEmail, string toName, string link)
        {
            var smtp = _configuration.GetSection("Smtp");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtp["FromName"], smtp["Username"]));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = "Mailora Şifre Yenileme";
            message.Body = new BodyBuilder
            {
                HtmlBody = $"<p>Şifrenizi yenilemek için aşağıdaki bağlantıya tıklayın. Bağlantı 30 dakika geçerlidir ve tek kullanımlıktır.</p>" +
                           $"<p><a href=\"{WebUtility.HtmlEncode(link)}\">Şifremi yenile</a></p>" +
                           $"<p>Bu isteği siz yapmadıysanız bu e-postayı yok sayabilirsiniz.</p>"
            }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(smtp["Host"], int.Parse(smtp["Port"]!), SecureSocketOptions.StartTls);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(smtp["Username"], smtp["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}