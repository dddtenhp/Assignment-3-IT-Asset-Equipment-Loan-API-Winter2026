using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _991727296_IT_ASSET_API.Data;
using _991727296_IT_ASSET_API.Model;
using System.Security.Claims;

namespace _991727296_IT_ASSET_API.Controllers
{
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. POST /api/checkout/{equipmentId} - Authenticated (Any)
        [Authorize]
        [HttpPost("api/checkout/{equipmentId}")]
        public async Task<IActionResult> Checkout(int equipmentId, [FromBody] CheckoutDto dto)
        {
            // Get the Logged-in User's ID from the Auth Cookie
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var equipment = await _context.Equipments.FindAsync(equipmentId);
            if (equipment == null) return NotFound("Equipment not found.");

            // Logic: Check if the asset is available
            if (!equipment.IsAvailable) return BadRequest("This equipment is already checked out by another user.");

            // Create the Loan record
            var loan = new Loan
            {
                UserId = userId!,
                EquipmentId = equipmentId,
                CheckoutDate = DateTime.Now,
                ExpectedReturnDate = DateTime.Now.AddDays(dto.DaysToBorrow)
            };

            // Update Equipment status to unavailable
            equipment.IsAvailable = false;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Equipment checked out successfully.", loanId = loan.LoanId });
        }

        // 2. POST /api/checkin/{loanId} - Authenticated (Any)
        [Authorize]
        [HttpPost("api/checkin/{loanId}")]
        public async Task<IActionResult> Checkin(int loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Equipment)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null) return NotFound("Loan record not found.");

            // Update Equipment status back to available
            if (loan.Equipment != null)
            {
                loan.Equipment.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Equipment returned successfully. It is now available for others." });
        }

        // 3. GET /api/loans/my-loans - Authenticated (Any)
        [Authorize]
        [HttpGet("api/loans/my-loans")]
        public async Task<IActionResult> GetMyLoans()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var loans = await _context.Loans
                .Include(l => l.Equipment)
                .Where(l => l.UserId == userId)
                .ToListAsync();

            return Ok(loans);
        }

        // 4. GET /api/loans/all - ITAdmin only
        [Authorize(Roles = "ITAdmin")]
        [HttpGet("api/loans/all")]
        public async Task<IActionResult> GetAllLoans()
        {
            var loans = await _context.Loans
                .Include(l => l.Equipment)
                .Include(l => l.User)
                .ToListAsync();

            return Ok(loans);
        }
    }
}