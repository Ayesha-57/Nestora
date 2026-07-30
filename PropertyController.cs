using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.Models;
using Nestora.ViewModels;
using System.IO;

namespace Nestora.Controllers
{
    public class PropertyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PropertyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================= LIST DETAIL OF PROPERTY =================
        [HttpGet("Property/Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
                return NotFound();

            bool isFavorite = false;

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                {
                    isFavorite = await _context.Favorites.AnyAsync(f =>
                        f.UserId == user.Id &&
                        f.PropertyId == property.Id);
                }
            }

            ViewBag.IsFavorite = isFavorite;

            ViewBag.SimilarProperties = await _context.Properties
                .Where(x =>
                    x.Id != property.Id &&
                    x.City == property.City &&
                    x.PropertyType == property.PropertyType &&
                    x.IsVerified)
                .Take(3)
                .ToListAsync();

            return View(property);
        }


        [HttpGet]
        public IActionResult Search(SearchViewModel search)
        {
            var query = _context.Properties.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                query = query.Where(x =>
                    x.Title.Contains(search.Keyword) ||
                    x.Description.Contains(search.Keyword));
            }

            if (!string.IsNullOrWhiteSpace(search.City))
            {
                query = query.Where(x => x.City == search.City);
            }

            if (!string.IsNullOrWhiteSpace(search.PropertyType))
            {
                query = query.Where(x => x.PropertyType == search.PropertyType);
            }

            if (!string.IsNullOrWhiteSpace(search.Purpose))
            {
                query = query.Where(x => x.Purpose == search.Purpose);
            }

            if (search.MinPrice.HasValue)
            {
                query = query.Where(x => x.Price >= search.MinPrice);
            }

            if (search.MaxPrice.HasValue)
            {
                query = query.Where(x => x.Price <= search.MaxPrice);
            }

            if (search.Bedrooms.HasValue)
            {
                query = query.Where(x => x.Bedrooms >= search.Bedrooms);
            }

            switch (search.SortBy)
            {
                case "price-low":

                    query = query.OrderBy(x => x.Price);

                    break;

                case "price-high":

                    query = query.OrderByDescending(x => x.Price);

                    break;

                case "bedrooms":

                    query = query.OrderByDescending(x => x.Bedrooms);

                    break;

                case "oldest":

                    query = query.OrderBy(x => x.CreatedAt);

                    break;

                default:

                    query = query.OrderByDescending(x => x.CreatedAt);

                    break;
            }

            return View(query.ToList());
        }

        // ================= BUY PROPERTY =================
        public async Task<IActionResult> Buy(
    string? City,
    string? PropertyType,
    decimal? MaxPrice,
    string? SortBy)
        {
            var properties = _context.Properties
                .Where(x => x.Purpose == "Sale");

            if (!string.IsNullOrEmpty(City))
                properties = properties.Where(x => x.City.Contains(City));

            if (!string.IsNullOrEmpty(PropertyType))
                properties = properties.Where(x => x.PropertyType == PropertyType);

            if (MaxPrice.HasValue)
                properties = properties.Where(x => x.Price <= MaxPrice);

            properties = SortBy switch
            {
                "price-low" => properties.OrderBy(x => x.Price),
                "price-high" => properties.OrderByDescending(x => x.Price),
                "latest" => properties.OrderByDescending(x => x.Id),
                _ => properties.OrderByDescending(x => x.Id)
            };

            var propertyList = await properties.ToListAsync();

            List<int> favoriteIds = new();

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                {
                    favoriteIds = await _context.Favorites
                        .Where(f => f.UserId == user.Id)
                        .Select(f => f.PropertyId)
                        .ToListAsync();
                }
            }

            ViewBag.FavoriteIds = favoriteIds;

            return View(propertyList);
        }

        // ================= RENT =================
        public IActionResult Rent(
    string? City,
    string? PropertyType,
    decimal? MaxPrice,
    string? SortBy)
        {
            var properties = _context.Properties
                .Where(p => p.Purpose == "Rent")
                .AsQueryable();

            if (!string.IsNullOrEmpty(City))
                properties = properties.Where(p => p.City.Contains(City));

            if (!string.IsNullOrEmpty(PropertyType))
                properties = properties.Where(p => p.PropertyType == PropertyType);

            if (MaxPrice.HasValue)
                properties = properties.Where(p => p.Price <= MaxPrice);

            switch (SortBy)
            {
                case "price-low":
                    properties = properties.OrderBy(p => p.Price);
                    break;

                case "price-high":
                    properties = properties.OrderByDescending(p => p.Price);
                    break;

                case "bedrooms":
                    properties = properties.OrderByDescending(p => p.Bedrooms);
                    break;
            }

            return View(properties.ToList());
        }

        // ================= ABOUT =================
        public IActionResult About()
        {
            return View();
        }
        public IActionResult ExploreMap()
        {
            var properties = _context.Properties.ToList();

            return View(properties);
        }

        // ================= LIST PROPERTY =================

        public IActionResult ListProperty()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ListProperty(Property property)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!await _userManager.IsInRoleAsync(user, "Owner"))
            {
                await _userManager.AddToRoleAsync(user, "Owner");
            }

            property.UserId = user.Id;
            property.OwnerName = string.IsNullOrEmpty(property.OwnerName) ? user.FullName : property.OwnerName;

            // If image validation fails, redirect back to form safely with TempData error instead of throwing a layout exception
            if (property.ImageFiles == null || !property.ImageFiles.Any())
            {
                TempData["Error"] = "Please upload at least one image.";
                return RedirectToAction("ListProperty");
            }

            

            Console.WriteLine("Images Received: " + property.ImageFiles?.Count);
            string uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/properties");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            List<PropertyImage> galleryImages = new List<PropertyImage>();

            if (property.ImageFiles != null && property.ImageFiles.Any())
            {
                int displayOrder = 1;

                foreach (var file in property.ImageFiles)
                {
                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(file.FileName);

                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    string imageUrl = "/images/properties/" + fileName;

                    // First uploaded image becomes cover image
                    if (string.IsNullOrEmpty(property.ImageUrl))
                    {
                        property.ImageUrl = imageUrl;
                    }

                    galleryImages.Add(new PropertyImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = displayOrder++
                    });
                }
            }

            // Save Property
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            // Link gallery images to property
            foreach (var image in galleryImages)
            {
                image.PropertyId = property.Id;
                _context.PropertyImages.Add(image);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Property Listed Successfully!";
                return RedirectToAction("Dashboard", "Owner");
        }

        // ================= MY PROPERTIES =================

        [Authorize]
        public async Task<IActionResult> MyProperties()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var properties = await _context.Properties
                .Where(p => p.UserId == user.Id)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(properties);
        }

        // ================= EDIT PROPERTY =================

        [Authorize]
        public async Task<IActionResult> EditProperty(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == user.Id);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> EditProperty(Property model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == model.Id && p.UserId == user.Id);

            if (property == null)
            {
                return NotFound();
            }

            property.Title = model.Title;
            property.Description = model.Description;
            property.City = model.City;
            property.AreaName = model.AreaName;
            property.Price = model.Price;
            property.Bedrooms = model.Bedrooms;
            property.Bathrooms = model.Bathrooms;
            property.Area = model.Area;
            property.AreaUnit = model.AreaUnit;
            property.Purpose = model.Purpose;
            property.PropertyType = model.PropertyType;
            property.Address = model.Address;
            property.OwnerName = model.OwnerName;
            property.OwnerPhone = model.OwnerPhone;
            property.OwnerEmail = model.OwnerEmail;

            property.Parking = model.Parking;
            property.Security = model.Security;
            property.Furnished = model.Furnished;
            property.Electricity = model.Electricity;
            property.Gas = model.Gas;
            property.Water = model.Water;

            property.Latitude = model.Latitude;
            property.Longitude = model.Longitude;

            if (model.ImageFiles != null && model.ImageFiles.Any())
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/properties");

                // Delete old image files from wwwroot
                foreach (var image in property.Images)
                {
                    string oldFile = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        image.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                    if (System.IO.File.Exists(oldFile))
                    {
                        System.IO.File.Delete(oldFile);
                    }
                }

                // Remove old image records from database
                _context.PropertyImages.RemoveRange(property.Images);

                property.Images.Clear();

                int displayOrder = 1;

                foreach (var file in model.ImageFiles)
                {
                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(file.FileName);

                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    string imageUrl = "/images/properties/" + fileName;

                    if (displayOrder == 1)
                    {
                        property.ImageUrl = imageUrl;
                    }

                    property.Images.Add(new PropertyImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = displayOrder++
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Property updated successfully!";

            return RedirectToAction(nameof(MyProperties));
        }

        // ================= DELETE PROPERTY =================
        // ================= DELETE PROPERTY (SHOW CONFIRMATION PAGE) =================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == user.Id);

            if (property == null)
                return NotFound();

            return View(property); // This loads your deleteproperty.cshtml view!
        }

        // ================= DELETE PROPERTY (CONFIRMED POST) =================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeletePropertyConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == user.Id);

            if (property == null)
                return NotFound();

            // Delete image files from wwwroot
            foreach (var image in property.Images)
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.PropertyImages.RemoveRange(property.Images);

            if (!string.IsNullOrEmpty(property.ImageUrl))
            {
                string coverPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", property.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (System.IO.File.Exists(coverPath))
                {
                    System.IO.File.Delete(coverPath);
                }
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Property deleted successfully!";
            return RedirectToAction(nameof(MyProperties));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(SendOwnerMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine(error.Key);

                    foreach (var e in error.Value.Errors)
                    {
                        Console.WriteLine(e.ErrorMessage);
                    }
                }

                return BadRequest(ModelState);
            }

            var property = await _context.Properties
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == model.PropertyId);

            if (property == null)
                return NotFound();

            var message = new OwnerMessages
            {
                PropertyId = property.Id,
                OwnerId = property.UserId,
                SenderName = model.SenderName,
                SenderEmail = model.SenderEmail,
                Subject = model.Subject,
                Message = model.Message,
                SentAt = DateTime.Now,
                IsRead = false
            };

            _context.OwnerMessages.Add(message);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Your message has been sent successfully.";

            return RedirectToAction(nameof(Details),
                new { id = property.Id });
        }
    }
}