using System.ComponentModel.DataAnnotations;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        public string ReceiverEmail { get; set; }

        [Required(ErrorMessage = "Konu zorunludur.")]
        [StringLength(200, ErrorMessage = "Konu en fazla 200 karakter olabilir.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesaj içeriği zorunludur.")]
        public string MessageDetail { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin.")]
        public int CategoryId { get; set; }
        public int? DraftId { get; set; }
    }
}