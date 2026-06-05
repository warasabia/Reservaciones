using System.ComponentModel.DataAnnotations;

namespace Reservaciones.DTOs.Room
{
    public class UpdateRoomDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3,
        ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "El valor debe ser mayor a cero.")]
        public int? Capacity { get; set; }

        public bool? isActive { get; set; }

    }
}
