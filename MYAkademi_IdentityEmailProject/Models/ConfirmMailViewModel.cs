using System.ComponentModel.DataAnnotations;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class ConfirmMailViewModel
    {
        public string Email { get; set; }

        [Required(ErrorMessage = "Doğrulama kodu gerekli.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Kod 6 haneli olmalıdır.")]
        public string Code { get; set; }
    }
}