using System.ComponentModel.DataAnnotations;

namespace _991727296_IT_ASSET_API.Model
{
    public class UpdateUserDto
    {
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

        public string? CurrentPassword { get; set; }

        [StringLength(100, MinimumLength = 6, ErrorMessage = "New password must be at least 6 characters long.")]
        public string? NewPassword { get; set; }
    }
}