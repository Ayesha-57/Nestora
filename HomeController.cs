using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.Models;

namespace Nestora.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var properties = _context.Properties
                                     .Include(p => p.Images)
                                     .ToList();

            return View(properties);
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessages model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.SentAt = DateTime.Now;
            model.IsRead = false;

            _context.ContactMessages.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Your message has been sent successfully.";

            return RedirectToAction(nameof(Contact));
        }
    }
}