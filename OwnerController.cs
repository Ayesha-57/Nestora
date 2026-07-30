using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.Models;
using Nestora.ViewModels;

namespace Nestora.Controllers
{
    [Authorize]
    public class OwnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OwnerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");


            var model = new OwnerDashboardViewModel
            {
                OwnerName = user.FullName,

                TotalProperties = await _context.Properties
                    .CountAsync(x => x.UserId == user.Id),

                VerifiedProperties = await _context.Properties
                    .CountAsync(x =>
                        x.UserId == user.Id &&
                        x.IsVerified),

                PendingProperties = await _context.Properties
                    .CountAsync(x =>
                        x.UserId == user.Id &&
                        !x.IsVerified),

                SaleProperties = await _context.Properties
                    .CountAsync(x =>
                        x.UserId == user.Id &&
                        x.Purpose == "Sale"),

                RentProperties = await _context.Properties
                    .CountAsync(x =>
                        x.UserId == user.Id &&
                        x.Purpose == "Rent"),

                TotalFavorites = await _context.Favorites
                    .CountAsync(x =>
                        x.Property.UserId == user.Id),

                RecentProperties = await _context.Properties
                    .Where(x => x.UserId == user.Id)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .ToListAsync(),

                    NewMessages = await _context.OwnerMessages
    .CountAsync(x =>
        x.OwnerId == user.Id &&
        !x.IsRead),
            };

            // Monthly Listings

            var monthlyData = await _context.Properties
                .Where(x => x.UserId == user.Id)
                .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(x => new
                {
                    Month = new DateTime(x.Key.Year, x.Key.Month, 1)
                                .ToString("MMM"),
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
                .Where(x => x.UserId == user.Id)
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


            model.RecentMessages = await _context.OwnerMessages
    .Where(x => x.OwnerId == user.Id)
    .OrderByDescending(x => x.SentAt)
    .Take(5)
    .ToListAsync();

            model.PendingVerification = await _context.Properties
                .Where(x => x.UserId == user.Id && !x.IsVerified)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync();

            model.LatestListing = await _context.Properties
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            model.TopProperty = await _context.Properties
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.Price)
                .FirstOrDefaultAsync();

            ViewBag.UnreadMessages = await _context.OwnerMessages
        .CountAsync(x =>
            x.OwnerId == user.Id &&
            !x.IsRead);

            return View(model);
        }

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Messages(string? search)
        {
            var owner = await _userManager.GetUserAsync(User);

            if (owner == null)
                return RedirectToAction("Login", "Account");

            var query = _context.OwnerMessages
                .Include(x => x.Property)
                .Where(x => x.OwnerId == owner.Id);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.SenderName.Contains(search) ||
                    x.Subject.Contains(search) ||
                    x.Property.Title.Contains(search));
            }

            var messages = await query
                .OrderByDescending(x => x.SentAt)
                .ToListAsync();

            return View(messages);
        }

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> MessageDetails(int id)
        {
            var owner = await _userManager.GetUserAsync(User);

            if (owner == null)
                return RedirectToAction("Login", "Account");

            var message = await _context.OwnerMessages
                .Include(x => x.Property)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.OwnerId == owner.Id);

            if (message == null)
                return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var owner = await _userManager.GetUserAsync(User);

            if (owner == null)
                return RedirectToAction("Login", "Account");

            var message = await _context.OwnerMessages
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.OwnerId == owner.Id);

            if (message == null)
                return NotFound();

            _context.OwnerMessages.Remove(message);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Message deleted successfully.";

            return RedirectToAction(nameof(Messages));
        }

    }
    }
