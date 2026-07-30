using Nestora.Models;

namespace Nestora.Data
{
        public static class SeedData
        {
            public static void Initialize(ApplicationDbContext context)
            {
                // If already seeded, don't seed again
                if (context.Properties.Any())
                    return;

                // ===========================
                // CREATE PROPERTIES
                // ===========================

                var villa = new Property
                {
                    Title = "Luxury Villa",
                    City = "Lahore",
                    Price = 25000000,
                    Bedrooms = 5,
                    Bathrooms = 4,
                    Area = 10,
                    Purpose = "Rent",
                    PropertyType = "House",
                    IsVerified = true,
                    ImageUrl = "/images/properties/house1.jpg",
                    Description = "Luxury villa with modern architecture and spacious rooms.",

                    Address = "DHA Phase 6, Lahore",
                    OwnerName = "Ali Hassan",
                    OwnerPhone = "03001234567",
                    OwnerEmail = "ali@gmail.com",

                    Parking = true,
                    Furnished = true,
                    Security = true,
                    Electricity = true,
                    Gas = true,
                    Water = true,

                    Status = "Available",

                    Latitude = 31.4697,
                    Longitude = 74.3850
                };

                var apartment = new Property
                {
                    Title = "Modern Apartment",
                    City = "Islamabad",
                    Price = 12000000,
                    Bedrooms = 3,
                    Bathrooms = 2,
                    Area = 5,
                    Purpose = "Sale",
                    PropertyType = "Apartment",
                    IsVerified = true,
                    ImageUrl = "/images/properties/apartment1.jpg",
                    Description = "Modern apartment with spacious rooms, modern kitchen and beautiful balcony.",

                    Address = "DHA Phase 5, Islamabad",
                    OwnerName = "Aiman Gul",
                    OwnerPhone = "03021234567",
                    OwnerEmail = "aiman@gmail.com",

                    Parking = true,
                    Furnished = true,
                    Security = true,
                    Electricity = true,
                    Gas = true,
                    Water = true,

                    Status = "Available",

                    Latitude = 33.6844,
                    Longitude = 73.0479
                };

                var familyHome = new Property
                {
                    Title = "Family Home",
                    City = "Karachi",
                    Price = 18000000,
                    Bedrooms = 4,
                    Bathrooms = 3,
                    Area = 8,
                    Purpose = "Sale",
                    PropertyType = "House",
                    IsVerified = true,
                    ImageUrl = "/images/properties/house2.jpg",
                    Description = "Modern family home with spacious rooms and peaceful surroundings.",

                    Address = "Bahria Town, Karachi",
                    OwnerName = "Anees Nasir",
                    OwnerPhone = "03001233427",
                    OwnerEmail = "anees@gmail.com",

                    Parking = true,
                    Furnished = true,
                    Security = true,
                    Electricity = true,
                    Gas = true,
                    Water = true,

                    Status = "Available",

                    Latitude = 24.8607,
                    Longitude = 67.0011
                };

                context.Properties.AddRange(villa, apartment, familyHome);

                // Save first so SQL generates IDs
                context.SaveChanges();

                // ===========================
                // APARTMENT GALLERY
                // ===========================

                context.PropertyImages.AddRange(

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/apartment1.jpg",
                        DisplayOrder = 1
                    },

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/livingroom.jpg",
                        DisplayOrder = 2
                    },

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/bedroom.jpg",
                        DisplayOrder = 3
                    },

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/bathroom.jpg",
                        DisplayOrder = 4
                    },

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/kitchen.jpg",
                        DisplayOrder = 5
                    },

                    new PropertyImage
                    {
                        PropertyId = apartment.Id,
                        ImageUrl = "/images/properties/garden.jpg",
                        DisplayOrder = 6
                    }

                );

                context.SaveChanges();
            }
        }
    }

