using Nestora.Models;

namespace Nestora.ViewModels
{
    public class VerificationViewModel
    {
        public int PendingCount { get; set; }

        public int VerifiedCount { get; set; }

        public int TotalProperties { get; set; }

        public List<Property> PendingProperties { get; set; } = new();

        public bool FoundVerifiedProperty { get; set; }

        public string SearchTerm { get; set; } = "";
    }
}