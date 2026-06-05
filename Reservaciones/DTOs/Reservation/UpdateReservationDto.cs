using System.ComponentModel.DataAnnotations;

namespace Reservaciones.DTOs.Reservation
{
    public class UpdateReservationDto
    {
        public int? idRoom { get; set; }


        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(200, MinimumLength = 3,
        ErrorMessage = "El nombre debe tener entre 3 y 200 caracteres.")]
        public string ReservedBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "El proposito es obligatorio.")]
        public string Purpose { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "El valor debe ser mayor a cero.")]

        [Required(ErrorMessage = "El tiempo de inicio es obligatorio.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "El tiempo de finalización es obligatorio.")]
        public DateTime EndDate { get; set; }

        [Required]
        [RegularExpression(
        "^(Pending|Confirmed|Cancelled)$",
        ErrorMessage = "Status debe ser Pending, Confirmed o Cancelled.")]
        public string Status { get; set; } = string.Empty;
    }
}
