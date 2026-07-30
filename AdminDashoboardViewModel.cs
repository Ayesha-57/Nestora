using Nestora.Models;

namespace Nestora.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }

        public int TotalProperties { get; set; }

        public int VerifiedProperties { get; set; }

        public int TotalFavorites { get; set; }

        public int TotalMessages { get; set; }

        public int PendingProperties { get; set; }

        public int SaleProperties { get; set; }

        public int RentProperties { get; set; }

        public List<Property> RecentProperties { get; set; } = new();

        public List<ApplicationUser> RecentUsers { get; set; } = new();

        public decimal AveragePropertyPrice { get; set; }

        public decimal HighestPropertyPrice { get; set; }

        public string MostPopularCity { get; set; } = "";

        public int MostPopularCityCount { get; set; }

        public int NewUsersThisMonth { get; set; }

        public int NewPropertiesThisMonth { get; set; }

        public List<string> MonthLabels { get; set; } = new();

        public List<int> MonthlyListings { get; set; } = new();

        public List<string> CityLabels { get; set; } = new();

        public List<int> CityPropertyCounts { get; set; } = new();
    }
}