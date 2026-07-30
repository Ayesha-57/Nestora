using Nestora.Models;

namespace Nestora.ViewModels
{
    public class OwnerDashboardViewModel
    {
        public string OwnerName { get; set; } = "";

        public int TotalProperties { get; set; }

        public int VerifiedProperties { get; set; }

        public int PendingProperties { get; set; }

        public int SaleProperties { get; set; }

        public int RentProperties { get; set; }

        public int TotalFavorites { get; set; }

        public int NewMessages { get; set; }

        public List<Property> RecentProperties { get; set; }
            = new();

        public List<string> MonthLabels { get; set; } = new();

        public List<int> MonthlyListings { get; set; } = new();

        public List<string> CityLabels { get; set; } = new();

        public List<int> CityPropertyCounts { get; set; } = new();

        public List<OwnerMessages> RecentMessages { get; set; } = new();

        public List<Property> PendingVerification { get; set; } = new();

        public Property? LatestListing { get; set; }

        public Property? TopProperty { get; set; }
    }
}