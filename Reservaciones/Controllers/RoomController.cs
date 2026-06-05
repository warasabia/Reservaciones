using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservaciones.Models;
using Reservaciones.Data;
using Reservaciones.DTOs.Room;
namespace Reservaciones.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }
        // GET api/room?isActive=true&search=texto
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] bool? IsActive,
            [FromQuery] string? search)
        {
            var query = _context.Room.AsQueryable();

            if (IsActive.HasValue)
                query = query.Where(t => t.IsActive == IsActive.Value);

            var rooms = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(rooms);
        }

        // GET api/room/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _context.Room.FindAsync(id);
            if (room == null)
                return NotFound(new { message = $"Room con id {id} no encontrado." });

            return Ok(room);
        }

        // POST api/room
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var room = new Room
            {
                Name = dto.Name,
                Capacity = dto.Capacity ?? 0,
                CreatedAt = DateTime.UtcNow
            };

            _context.Room.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }

        // PUT api/room/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Room.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Room con id {id} no encontrado." });

            existing.Name = dto.Name;
            existing.Capacity = dto.Capacity ?? existing.Capacity;
            existing.IsActive = dto.isActive ?? existing.IsActive;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // PATCH api/room/{id}/cancel
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var room = await _context.Room.FindAsync(id);
            if (room == null)
                return NotFound(new { message = $"Room con id {id} no encontrado." });

            room.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Room con id {id} cancelado correctamente." });
        }

        // DELETE api/room/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Room.FindAsync(id);
            if (room == null)
                return NotFound(new { message = $"Room con id {id} no encontrado." });

            // No se puede eliminar una sala con reservaciones futuras activas
            var hasActiveReservations = await _context.Reservation.AnyAsync(r =>
                r.RoomId == id &&
                r.Status != "Cancelled" &&
                r.StartDate > DateTime.UtcNow);

            if (hasActiveReservations)
                return Conflict(new { message = "No se puede eliminar una sala con reservaciones futuras activas." });

            _context.Room.Remove(room);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Room con id {id} eliminado correctamente." });
        }
    }
}
