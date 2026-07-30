using System.ComponentModel.DataAnnotations;

namespace Nestora.Models
{
    public class OwnerMessages
    {
        public int Id { get; set; }

        [Required]
        public string SenderName { get; set; } = "";

        [Required]
        public string SenderEmail { get; set; } = "";

        [Required]
        public string Subject { get; set; } = "";

        [Required]
        public string Message { get; set; } = "";

        public DateTime SentAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; }

        // Owner receiving the message
        public string OwnerId { get; set; } = "";

        public ApplicationUser? Owner { get; set; }

        // Property the inquiry is about
        public int PropertyId { get; set; }

        public Property? Property { get; set; }
    }
}