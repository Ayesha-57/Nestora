namespace Nestora.ViewModels
{
    public class UserManagementViewModel
    {
        public string UserId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime JoinedDate { get; set; }

        public int PropertyCount { get; set; }

        public bool IsAdmin { get; set; }
    }
}