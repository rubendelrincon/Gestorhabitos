using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestorhabitos.Models.Entities
{
    /// <summary>
    /// Representa el registro diario del cumplimiento de un hábito
    /// </summary>
    public class RegistroCumplimiento
    {
        [Key]
        public int RegistroId { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required]
        public bool Completado { get; set; } = false;

        [StringLength(300, ErrorMessage = "Las notas no pueden exceder los 300 caracteres")]
        public string? Notas { get; set; }

        // Relación con Hábito
        [Required]
        public int HabitoId { get; set; }

        [ForeignKey("HabitoId")]
        public virtual Habito? Habito { get; set; }
    }
}
