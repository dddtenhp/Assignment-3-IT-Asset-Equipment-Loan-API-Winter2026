using System.ComponentModel.DataAnnotations;

namespace _991727296_IT_ASSET_API.Model
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty;
        [Required]
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}