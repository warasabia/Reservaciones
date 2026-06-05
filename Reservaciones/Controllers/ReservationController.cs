using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservaciones.Data;
using Reservaciones.DTOs.Reservation;
using Reservaciones.Models;

namespace Reservaciones.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservationController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/reservation?roomId=1&status=Pending&reservedBy=Juan&startDate=2026-01-01&endDate=2026-12-31&page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? roomId,
            [FromQuery] string? status,
            [FromQuery] string? reservedBy,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.Reservation.Include(r => r.Room).AsQueryable();

            if (roomId.HasValue)
                query = query.Where(r => r.RoomId == roomId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(r => r.Status == status);

            if (!string.IsNullOrWhiteSpace(reservedBy))
                query = query.Where(r => r.ReservedBy.Contains(reservedBy));

            if (startDate.HasValue)
                query = query.Where(r => r.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.EndDate <= endDate.Value);

            var totalCount = await query.CountAsync();

            var reservations = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                data = reservations
            });
        }

        // GET api/reservation/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _context.Reservation
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound(new { message = $"Reservación con id {id} no encontrada." });

            return Ok(reservation);
        }

        // POST api/reservation
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validar que el Room exista y esté activo
            var room = await _context.Room.FindAsync(dto.idRoom);
            if (room == null)
                return NotFound(new { message = $"Room con id {dto.idRoom} no encontrado." });

            if (!room.IsActive)
                return BadRequest(new { message = "No se puede reservar en una sala inactiva." });

            // Validar fechas
            if (dto.StartTime <= DateTime.UtcNow)
                return BadRequest(new { message = "StartTime debe ser mayor a la fecha y hora actual." });

            if (dto.EndTime <= dto.StartTime)
                return BadRequest(new { message = "EndTime debe ser mayor a StartTime." });

            // Validar conflicto de horario (ignorar reservaciones canceladas)
            var conflict = await _context.Reservation.AnyAsync(r =>
                r.RoomId == dto.idRoom &&
                r.Status != "Cancelled" &&
                r.StartDate < dto.EndTime &&
                r.EndDate > dto.StartTime);

            if (conflict)
                return Conflict(new { message = "El horario solicitado se traslada con una reservación existente." });

            var reservation = new Reservation
            {
                RoomId = dto.idRoom!.Value,
                ReservedBy = dto.ReservedBy,
                Purpose = dto.Purpose,
                StartDate = dto.StartTime,
                EndDate = dto.EndTime,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Reservation.Add(reservation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }

        // PUT api/reservation/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateReservationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reservation = await _context.Reservation.FindAsync(id);
            if (reservation == null)
                return NotFound(new { message = $"Reservación con id {id} no encontrada." });

            // No se puede modificar una reservación cancelada
            if (reservation.Status == "Cancelled")
                return BadRequest(new { message = "No se puede modificar una reservación cancelada." });

            // Validar que el Room exista y esté activo
            var roomId = dto.idRoom ?? reservation.RoomId;
            var room = await _context.Room.FindAsync(roomId);
            if (room == null)
                return NotFound(new { message = $"Room con id {roomId} no encontrado." });

            if (!room.IsActive)
                return BadRequest(new { message = "No se puede reservar en una sala inactiva." });

            // Validar fechas
            if (dto.StartDate <= DateTime.UtcNow)
                return BadRequest(new { message = "StartTime debe ser mayor a la fecha y hora actual." });

            if (dto.EndDate <= dto.StartDate)
                return BadRequest(new { message = "EndTime debe ser mayor a StartTime." });

            // Validar conflicto de horario (ignorar canceladas y la misma reservación)
            var conflict = await _context.Reservation.AnyAsync(r =>
                r.Id != id &&
                r.RoomId == roomId &&
                r.Status != "Cancelled" &&
                r.StartDate < dto.EndDate &&
                r.EndDate > dto.StartDate);

            if (conflict)
                return Conflict(new { message = "El horario solicitado se traslapa con una reservación existente." });

            reservation.RoomId = roomId;
            reservation.ReservedBy = dto.ReservedBy;
            reservation.Purpose = dto.Purpose;
            reservation.StartDate = dto.StartDate;
            reservation.EndDate = dto.EndDate;
            reservation.Status = dto.Status;

            await _context.SaveChangesAsync();
            return Ok(reservation);
        }

        // DELETE api/reservation/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _context.Reservation.FindAsync(id);
            if (reservation == null)
                return NotFound(new { message = $"Reservación con id {id} no encontrada." });

            // No se puede eliminar una reservación cancelada (ya está inactiva)
            if (reservation.Status == "Cancelled")
                return BadRequest(new { message = "No se puede eliminar una reservación ya cancelada." });

            _context.Reservation.Remove(reservation);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Reservación con id {id} eliminada correctamente." });
        }
    }
}
