using System.ComponentModel.DataAnnotations;

namespace Nestora.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        [Required]
        public int PropertyId { get; set; }

        public Property Property { get; set; } = null!;

        public DateTime AddedOn { get; set; } = DateTime.Now;
    }
}