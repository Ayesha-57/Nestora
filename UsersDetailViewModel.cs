using Nestora.Models;

namespace Nestora.ViewModels
{
    public class UserDetailsViewModel
    {
        public ApplicationUser User { get; set; }

        public List<Property> Properties { get; set; }
        public bool IsAdmin { get; set; }
    }
}