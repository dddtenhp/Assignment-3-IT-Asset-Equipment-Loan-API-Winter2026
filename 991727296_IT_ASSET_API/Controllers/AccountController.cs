using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _991727296_IT_ASSET_API.Model;
using System.Security.Claims;

namespace _991727296_IT_ASSET_API.Controllers
{
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // POST /api/account/register - Anonymous
        [HttpPost("api/account/register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmployeeId = model.EmployeeId,
                Department = model.Department
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Employee"); // Mặc định là Employee
                return Ok(new { message = "Registered successfully" });
            }
            return BadRequest(result.Errors);
        }

        // POST /api/account/login - Anonymous
        [HttpPost("api/account/login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, isPersistent: true, lockoutOnFailure: false);
            if (result.Succeeded) return Ok(new { message = "Logged in" });
            return Unauthorized();
        }

        // POST /api/account/logout - Authenticated
        [Authorize]
        [HttpPost("api/account/logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { message = "Logged out" });
        }

        // GET /api/users - ITAdmin only
        [Authorize(Roles = "ITAdmin")]
        [HttpGet("api/users")]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _userManager.Users.ToListAsync());
        }

        // GET /api/users/me - Authenticated
        [Authorize]
        [HttpGet("api/users/me")]
        public async Task<IActionResult> GetMe()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            return Ok(user);
        }

        // PUT /api/users/update - Authenticated
        [Authorize]
        [HttpPut("api/users/update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();

            if (!string.IsNullOrEmpty(model.PhoneNumber)) user.PhoneNumber = model.PhoneNumber;

            if (!string.IsNullOrEmpty(model.CurrentPassword) && !string.IsNullOrEmpty(model.NewPassword))
            {
                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (!result.Succeeded) return BadRequest(result.Errors);
            }

            await _userManager.UpdateAsync(user);
            return Ok(new { message = "Profile updated" });
        }
    }
}