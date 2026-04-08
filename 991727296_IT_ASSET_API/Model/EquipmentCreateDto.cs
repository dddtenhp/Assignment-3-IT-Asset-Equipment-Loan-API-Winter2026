using System.ComponentModel.DataAnnotations;

namespace _991727296_IT_ASSET_API.Model
{
    public class EquipmentCreateDto
    {
        [Required(ErrorMessage = "Asset Tag is required.")]
        [StringLength(20, ErrorMessage = "Asset Tag cannot exceed 20 characters.")]
        public string AssetTag { get; set; } = string.Empty;

        [Required(ErrorMessage = "Device Name is required.")]
        [StringLength(100, ErrorMessage = "Device Name cannot exceed 100 characters.")]
        public string DeviceName { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }
}