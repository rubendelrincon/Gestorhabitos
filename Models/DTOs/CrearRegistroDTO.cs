using System.ComponentModel.DataAnnotations;

namespace Gestorhabitos.Models.DTOs
{
    /// <summary>
    /// DTO para crear un registro de cumplimiento
    /// </summary>
    public class CrearRegistroDTO
    {
        [Required]
        public int HabitoId { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Display(Name = "Completado")]
        public bool Completado { get; set; } = false;

        [StringLength(300, ErrorMessage = "Las notas no pueden exceder los 300 caracteres")]
        [Display(Name = "Notas")]
        public string? Notas { get; set; }
    }
}
