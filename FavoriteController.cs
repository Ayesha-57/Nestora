using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.Models;

namespace Nestora.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var favorites = await _context.Favorites
                .Include(f => f.Property)
                .ThenInclude(p => p.Images)
                .Where(f => f.UserId == user.Id)
                .ToListAsync();

            return View(favorites);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int propertyId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(x =>
                    x.UserId == user.Id &&
                    x.PropertyId == propertyId);

            if (favorite == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = user.Id,
                    PropertyId = propertyId
                });
            }
            else
            {
                _context.Favorites.Remove(favorite);
            }

            await _context.SaveChangesAsync();

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}