using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestorhabitos.Models.Entities
{
    /// <summary>
    /// Representa un hábito personal del usuario
    /// </summary>
    public class Habito
    {
        [Key]
        public int HabitoId { get; set; }

        [Required(ErrorMessage = "El nombre del hábito es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La frecuencia es obligatoria")]
        [StringLength(50)]
        public string Frecuencia { get; set; } = "Diario"; // Diario, Semanal, Mensual

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        // Relación con Usuario
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? Usuario { get; set; }

        // Relación con RegistrosCumplimiento
        public virtual ICollection<RegistroCumplimiento> RegistrosCumplimiento { get; set; } = new List<RegistroCumplimiento>();
    }
}
