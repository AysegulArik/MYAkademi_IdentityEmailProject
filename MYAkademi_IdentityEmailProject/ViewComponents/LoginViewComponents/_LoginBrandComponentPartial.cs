

using Microsoft.AspNetCore.Mvc;

namespace MYAkademi_IdentityEmailProject.ViewComponents.LoginViewComponents
{
    public class _LoginBrandComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
