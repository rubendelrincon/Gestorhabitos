using System.ComponentModel.DataAnnotations;

namespace Gestorhabitos.Models.DTOs
{
    /// <summary>
    /// DTO para editar un hábito existente
    /// </summary>
    public class EditarHabitoDTO
    {
        public int HabitoId { get; set; }

        [Required(ErrorMessage = "El nombre del hábito es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        [Display(Name = "Nombre del Hábito")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La frecuencia es obligatoria")]
        [Display(Name = "Frecuencia")]
        public string Frecuencia { get; set; } = "Diario";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;
    }
}
