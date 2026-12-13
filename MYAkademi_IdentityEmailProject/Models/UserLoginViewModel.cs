using System.ComponentModel.DataAnnotations;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class UserLoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta gerekli")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Şifre gerekli")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}