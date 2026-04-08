using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _991727296_IT_ASSET_API.Model
{
    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; 

        [Required]
        public int EquipmentId { get; set; }

        public DateTime CheckoutDate { get; set; } = DateTime.Now;
        public DateTime ExpectedReturnDate { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser? User { get; set; }

        [ForeignKey("EquipmentId")]
        public virtual Equipment? Equipment { get; set; }
    }
}