namespace Nestora.Models
{
    public class SearchViewModel
    {
        public string? Keyword { get; set; }

        public string? City { get; set; }

        public string? Area { get; set; }

        public string? PropertyType { get; set; }

        public string? Purpose { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public int? Bedrooms { get; set; }

        public int? Bathrooms { get; set; }

        public string? SortBy { get; set; }
    }
}