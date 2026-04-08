using System.ComponentModel.DataAnnotations;

namespace _991727296_IT_ASSET_API.Model
{
    public class Equipment
    {
        [Key]
        public int EquipmentId { get; set; }
        [Required]
        public string AssetTag { get; set; } = string.Empty;
        [Required]
        public string DeviceName { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
    }
}