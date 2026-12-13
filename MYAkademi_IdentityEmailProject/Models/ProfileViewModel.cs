using System.ComponentModel.DataAnnotations;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 karakter olmalıdır.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad 2-50 karakter olmalıdır.")]
        public string Surname { get; set; } = "";

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        public string? Description { get; set; }

        public IFormFile? Photo { get; set; } 

       
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int ReceivedCount { get; set; }
        public int SentCount { get; set; }
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
    }
}