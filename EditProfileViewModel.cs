using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nestora.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your phone number.")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please enter your city.")]
        public string? City { get; set; }
        [Required(ErrorMessage = "Please enter your Bio.")]
        public string? Bio { get; set; }

        // NEW
        public IFormFile? ProfileImageFile { get; set; }
    }
}