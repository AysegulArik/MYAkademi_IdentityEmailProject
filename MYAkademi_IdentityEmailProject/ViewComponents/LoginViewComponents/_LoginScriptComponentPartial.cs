using Microsoft.AspNetCore.Mvc;

namespace MYAkademi_IdentityEmailProject.ViewComponents.LoginViewComponents
{
    public class _LoginScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
