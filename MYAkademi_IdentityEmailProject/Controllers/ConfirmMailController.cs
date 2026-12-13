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
    public class ConfirmMailController : Controller
    {
        private const int CodeLifetimeMinutes = 10;
        private const int MaxAttempts = 5;
        private const int ResendCooldownSeconds = 60;

        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public ConfirmMailController(UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var email = TempData.Peek("Email") as string;
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("SignIn", "Login");

            return View(new ConfirmMailViewModel { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ConfirmMailViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || user.EmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "Doğrulama kodu hatalı.");
                return View(model);
            }

          
            var expired = user.ValidCodeCreatedAt == null ||
                          DateTime.UtcNow > user.ValidCodeCreatedAt.Value.AddMinutes(CodeLifetimeMinutes);
            if (user.ValidCode == null || expired || user.ValidCodeAttempts >= MaxAttempts)
            {
                ModelState.AddModelError(string.Empty,
                    "Kodun süresi doldu veya deneme hakkınız bitti. Lütfen yeni kod isteyin.");
                return View(model);
            }

            if (user.ValidCode.ToString() != model.Code)
            {
                user.ValidCodeAttempts++;
                await _userManager.UpdateAsync(user);

                var left = MaxAttempts - user.ValidCodeAttempts;
                ModelState.AddModelError(string.Empty, left > 0
                    ? $"Doğrulama kodu hatalı. {left} deneme hakkınız kaldı."
                    : "Çok fazla hatalı deneme. Lütfen yeni kod isteyin.");
                return View(model);
            }

            user.EmailConfirmed = true;
            user.ValidCode = null;
            user.ValidCodeCreatedAt = null;
            user.ValidCodeAttempts = 0;
            await _userManager.UpdateAsync(user);

            TempData.Remove("Email");
            return RedirectToAction("SignIn", "Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resend(string email)
        {
            TempData["Email"] = email; 

            var user = await _userManager.FindByEmailAsync(email ?? "");

            
            if (user != null && !user.EmailConfirmed)
            {
                var wait = user.ValidCodeCreatedAt == null ? 0 :
                    ResendCooldownSeconds - (DateTime.UtcNow - user.ValidCodeCreatedAt.Value).TotalSeconds;

                if (wait > 0)
                {
                    TempData["Info"] = $"Yeni kod için {Math.Ceiling(wait)} saniye beklemelisiniz.";
                    return RedirectToAction("Index");
                }

                var code = RandomNumberGenerator.GetInt32(100000, 1000000);
                user.ValidCode = code;
                user.ValidCodeCreatedAt = DateTime.UtcNow;
                user.ValidCodeAttempts = 0;
                await _userManager.UpdateAsync(user);

                try { await SendCodeMailAsync(user.Email!, $"{user.Name} {user.Surname}", code); }
                catch {  }
            }

            TempData["Info"] = "Hesap doğrulanmamışsa yeni kod e-postanıza gönderildi.";
            return RedirectToAction("Index");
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
                TextBody = $"Doğrulama kodunuz: {code}\nKod {CodeLifetimeMinutes} dakika geçerlidir."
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