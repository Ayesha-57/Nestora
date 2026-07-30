using Microsoft.AspNetCore.Identity;

namespace Nestora.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string FullName { get; set; } = string.Empty;

        public string ProfileImage { get; set; } = "/images/users/default-user.jpeg";

        public DateTime JoinedOn { get; set; } = DateTime.Now;

        public string Bio { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Property> Properties { get; set; }
    = new List<Property>();

        public string City { get; set; } = string.Empty;

        public bool IsVerified { get; set; } = false;
        public ICollection<Favorite> Favorites { get; set; }
    = new List<Favorite>();
        public DateTime? VerifiedOn { get; set; }
    }
}