using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _991727296_IT_ASSET_API.Data;
using _991727296_IT_ASSET_API.Model;
using System.Security.Claims;

namespace _991727296_IT_ASSET_API.Controllers
{
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NotificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. POST /api/notifications/generate-overdue - ITAdmin only
        [Authorize(Roles = "ITAdmin")]
        [HttpPost("api/notifications/generate-overdue")]
        public async Task<IActionResult> GenerateOverdueNotifications()
        {

            var overdueLoans = await _context.Loans
                .Include(l => l.Equipment)
                .Include(l => l.User)
                .Where(l => l.Equipment!.IsAvailable == false && l.ExpectedReturnDate < DateTime.Now)
                .ToListAsync();

            int count = 0;
            foreach (var loan in overdueLoans)
            {
                bool alreadyNotified = await _context.Notifications
                    .AnyAsync(n => n.UserId == loan.UserId && n.Message.Contains(loan.Equipment!.AssetTag) && !n.IsRead);

                if (!alreadyNotified)
                {
                    var notification = new Notification
                    {
                        UserId = loan.UserId,
                        Message = $"OVERDUE: Your loan for {loan.Equipment!.DeviceName} (Tag: {loan.Equipment.AssetTag}) was due on {loan.ExpectedReturnDate:yyyy-MM-dd}.",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    };
                    _context.Notifications.Add(notification);
                    count++;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Generated {count} new overdue notifications." });
        }

        // 2. GET /api/notifications/my-alerts - Authenticated (Any)
        [Authorize]
        [HttpGet("api/notifications/my-alerts")]
        public async Task<IActionResult> GetMyAlerts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var alerts = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return Ok(alerts);
        }

        // 3. PUT /api/notifications/{id}/read - Authenticated (Any)
        [Authorize]
        [HttpPut("api/notifications/{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null) return NotFound();

            if (notification.UserId != userId) return Forbid();

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Notification marked as read." });
        }
    }
}