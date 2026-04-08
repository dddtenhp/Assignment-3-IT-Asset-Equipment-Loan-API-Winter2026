using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _991727296_IT_ASSET_API.Data;
using _991727296_IT_ASSET_API.Model;
using System.Security.Claims;

namespace _991727296_IT_ASSET_API.Controllers
{
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet("api/equipment")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Equipments.ToListAsync());
        }

        [Authorize]
        [HttpGet("api/equipment/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Equipments.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [Authorize(Roles = "ITAdmin")]
        [HttpPost("api/equipment")]
        public async Task<IActionResult> Create([FromBody] EquipmentCreateDto dto)
        {
            var equipment = new Equipment { AssetTag = dto.AssetTag, DeviceName = dto.DeviceName, IsAvailable = true };
            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();
            return Ok(equipment);
        }

        [Authorize(Roles = "ITAdmin")]
        [HttpPut("api/equipment/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EquipmentCreateDto dto)
        {
            var item = await _context.Equipments.FindAsync(id);
            if (item == null) return NotFound();

            item.AssetTag = dto.AssetTag;
            item.DeviceName = dto.DeviceName;
            item.IsAvailable = dto.IsAvailable;

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [Authorize(Roles = "ITAdmin")]
        [HttpDelete("api/equipment/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Equipments.FindAsync(id);
            if (item == null) return NotFound();
            _context.Equipments.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Deleted successfully" });
        }

        
    }
}