using Microsoft.AspNetCore.Identity;
namespace _991727296_IT_ASSET_API.Model
{
    public class AppUser : IdentityUser
    {
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
    }
}
