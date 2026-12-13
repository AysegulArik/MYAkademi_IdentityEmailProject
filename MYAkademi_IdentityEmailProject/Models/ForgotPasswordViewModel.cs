using System.ComponentModel.DataAnnotations;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        public string Email { get; set; }
    }
}