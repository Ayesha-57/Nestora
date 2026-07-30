using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.Models;
using Nestora.ViewModels;

namespace Nestora.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),

                TotalProperties = await _context.Properties.CountAsync(),

                VerifiedProperties = await _context.Properties.CountAsync(x => x.IsVerified),

                PendingProperties = await _context.Properties.CountAsync(x => !x.IsVerified),

                SaleProperties = await _context.Properties.CountAsync(x => x.Purpose == "Sale"),

                RentProperties = await _context.Properties.CountAsync(x => x.Purpose == "Rent"),

                RecentProperties = await _context.Properties
                    .OrderByDescending(x => x.Id)
                    .Take(5)
                    .ToListAsync(),

               RecentUsers = await _userManager.Users
                    .Take(5)
                    .ToListAsync(),
                    
                TotalFavorites = await _context.Favorites.CountAsync(),

                TotalMessages = await _context.ContactMessages.CountAsync(),
            };

            return View(model);

        }

        public async Task<IActionResult> Properties(
    string? search,
    bool? verified)
        {
            var query = _context.Properties.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.City.Contains(search));
            }

            if (verified.HasValue)
            {
                query = query.Where(x =>
                    x.IsVerified == verified.Value);
            }

            var properties = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(properties);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Verify(int id)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(x => x.Id == id);

            if (property == null)
                return NotFound();

            property.IsVerified = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Property verified successfully.";

            return RedirectToAction(nameof(Properties));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var property = await _context.Properties
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (property == null)
                return NotFound();

            // Delete gallery images from database
            _context.PropertyImages.RemoveRange(property.Images);

            // Delete property
            _context.Properties.Remove(property);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Property deleted successfully.";

            return RedirectToAction(nameof(Properties));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users(string? search)
        {
            var users = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(x =>
                    x.FullName.Contains(search) ||
                    x.Email.Contains(search));
            }

            var model = new List<UserManagementViewModel>();

            foreach (var user in await users.ToListAsync())
            {
                model.Add(new UserManagementViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    JoinedDate = user.CreatedAt,
                    PropertyCount = await _context.Properties
                                        .CountAsync(x => x.UserId == user.Id),
                    IsAdmin = await _userManager.IsInRoleAsync(user, "Admin")
                });
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // Prevent deleting yourself
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser != null && currentUser.Id == user.Id)
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(Users));
            }

            var properties = await _context.Properties
                .Where(x => x.UserId == user.Id)
                .ToListAsync();

            _context.Properties.RemoveRange(properties);

            await _context.SaveChangesAsync();

            await _userManager.DeleteAsync(user);

            TempData["Success"] = "User deleted successfully.";

            return RedirectToAction(nameof(Users));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var properties = await _context.Properties
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var model = new UserDetailsViewModel
            {
                User = user,
                Properties = properties,
                IsAdmin = await _userManager.IsInRoleAsync(user, "Admin")
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Verification(string? search)
        {
            var query = _context.Properties
                .Where(x => !x.IsVerified);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.City.Contains(search));
            }

            var pending = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            bool verifiedExists = false;

            if (!pending.Any() && !string.IsNullOrWhiteSpace(search))
            {
                verifiedExists = await _context.Properties.AnyAsync(x =>
                    x.IsVerified &&
                    (x.Title.Contains(search) ||
                     x.City.Contains(search)));
            }

            var model = new VerificationViewModel
            {
                PendingCount = await _context.Properties.CountAsync(x => !x.IsVerified),

                VerifiedCount = await _context.Properties.CountAsync(x => x.IsVerified),

                TotalProperties = await _context.Properties.CountAsync(),

                PendingProperties = pending,

                FoundVerifiedProperty = verifiedExists,

                SearchTerm = search ?? ""
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Statistics()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),

                TotalProperties = await _context.Properties.CountAsync(),

                VerifiedProperties = await _context.Properties
                    .CountAsync(x => x.IsVerified),

                PendingProperties = await _context.Properties
                    .CountAsync(x => !x.IsVerified),

                SaleProperties = await _context.Properties
                    .CountAsync(x => x.Purpose == "Sale"),

                RentProperties = await _context.Properties
                    .CountAsync(x => x.Purpose == "Rent"),

                TotalFavorites = await _context.Favorites.CountAsync(),

                TotalMessages = await _context.ContactMessages.CountAsync(),

                AveragePropertyPrice = await _context.Properties.AnyAsync()
                    ? await _context.Properties.AverageAsync(x => x.Price)
                    : 0,

                HighestPropertyPrice = await _context.Properties.AnyAsync()
                    ? await _context.Properties.MaxAsync(x => x.Price)
                    : 0,

                NewUsersThisMonth = await _userManager.Users
                    .CountAsync(x => x.CreatedAt.Month == currentMonth &&
                                     x.CreatedAt.Year == currentYear),

                NewPropertiesThisMonth = await _context.Properties
                    .CountAsync(x => x.CreatedAt.Month == currentMonth &&
                                     x.CreatedAt.Year == currentYear)
            };

            var city = await _context.Properties
                .GroupBy(x => x.City)
                .Select(x => new
                {
                    City = x.Key,
                    Count = x.Count()
                })
                .OrderByDescending(x => x.Count)
                .FirstOrDefaultAsync();

            if (city != null)
            {
                model.MostPopularCity = city.City;
                model.MostPopularCityCount = city.Count;
            }

            // Monthly Listings
            var monthlyData = await _context.Properties
                .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(x => new
                {
                    Month = new DateTime(x.Key.Year, x.Key.Month, 1).ToString("MMM"),
                    Count = x.Count()
                })
                .ToListAsync();

            model.MonthLabels = monthlyData
                .Select(x => x.Month)
                .ToList();

            model.MonthlyListings = monthlyData
                .Select(x => x.Count)
                .ToList();


            // Top Cities
            var cityData = await _context.Properties
                .GroupBy(x => x.City)
                .OrderByDescending(x => x.Count())
                .Take(5)
                .Select(x => new
                {
                    City = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            model.CityLabels = cityData
                .Select(x => x.City)
                .ToList();

            model.CityPropertyCounts = cityData
                .Select(x => x.Count)
                .ToList();

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Messages(string? search)
        {
            var query = _context.ContactMessages.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.Subject.Contains(search));
            }

            var messages = await query
                .OrderByDescending(x => x.SentAt)
                .ToListAsync();

            return View(messages);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MessageDetails(int id)
        {
            var message = await _context.ContactMessages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (message == null)
                return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _context.ContactMessages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (message == null)
                return NotFound();

            _context.ContactMessages.Remove(message);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Message deleted successfully.";

            return RedirectToAction(nameof(Messages));
        }
    }
    }