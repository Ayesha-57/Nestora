using Nestora.Models;

namespace Nestora.ViewModels
{
    public class AdminNotificationViewModel
    {
        public List<ContactMessages> Messages { get; set; } = new();

        public List<Property> PendingProperties { get; set; } = new();

        public int TotalNotifications =>
            Messages.Count + PendingProperties.Count;
    }
}