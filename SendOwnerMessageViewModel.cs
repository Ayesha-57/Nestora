using System.ComponentModel.DataAnnotations;

namespace Nestora.ViewModels
{
    public class SendOwnerMessageViewModel
    {
        public int PropertyId { get; set; }

        [Required]
        public string SenderName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string SenderEmail { get; set; } = "";

        [Required]
        public string Subject { get; set; } = "";

        [Required]
        public string Message { get; set; } = "";
    }
}