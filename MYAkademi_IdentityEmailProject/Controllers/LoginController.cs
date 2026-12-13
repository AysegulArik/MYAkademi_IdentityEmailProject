
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            
            var user = await _userManager.FindByNameAsync(model.UserName)
                       ?? await _userManager.FindByEmailAsync(model.UserName);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            
            if (!user.EmailConfirmed)
            {
                if (await _userManager.CheckPasswordAsync(user, model.Password))
                {
                    TempData["Email"] = user.Email;
                    return RedirectToAction("Index", "ConfirmMail");
                }

                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToAction("Index", "Dashboard");

            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme. Lütfen daha sonra tekrar deneyin.");
            else
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("SignIn", "Login");
        }


    }
}