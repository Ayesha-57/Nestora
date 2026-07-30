using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Nestora.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }
        [NotMapped]
        public List<IFormFile>? ImageFiles { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        public string AreaName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Bedrooms { get; set; }

        public int Bathrooms { get; set; }

        public double Area { get; set; }

        public string AreaUnit { get; set; } = "Marla";

        public string Purpose { get; set; } = string.Empty;

        public string PropertyType { get; set; } = string.Empty;

        public bool IsVerified { get; set; }

        public string Status { get; set; } = "Available";

        public double Latitude { get; set; }

        public double Longitude { get; set; }
        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship
        public ICollection<PropertyImage> Images { get; set; }
            = new List<PropertyImage>();

        public string? Address { get; set; }

        public string? OwnerName { get; set; }

        public string? OwnerPhone { get; set; }

        public string? OwnerEmail { get; set; }

        public bool Parking { get; set; }

        public bool Furnished { get; set; }

        public bool Security { get; set; }

        public bool Electricity { get; set; }

        public bool Gas { get; set; }

        public bool Water { get; set; }

        public ICollection<Favorite> Favorites { get; set; }
    = new List<Favorite>();
    }
}