using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestora.Data;
using Nestora.ViewModels;

namespace Nestora.ViewComponents
{
    public class AdminNotificationsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public AdminNotificationsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var unreadMessages = await _context.ContactMessages
              
              .OrderByDescending(x => x.SentAt)
              .Take(5)
              .ToListAsync();

            var pendingProperties = await _context.Properties
                .Where(x => !x.IsVerified)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync();
            return View(new AdminNotificationViewModel
            {
                Messages = unreadMessages,
                PendingProperties = pendingProperties
            });
        }


    }
}