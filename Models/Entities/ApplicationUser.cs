using Microsoft.AspNetCore.Identity;

namespace Gestorhabitos.Models.Entities
{
    /// <summary>
    /// Usuario de la aplicación que extiende IdentityUser
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string? NombreCompleto { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relación con Hábitos
        public virtual ICollection<Habito> Habitos { get; set; } = new List<Habito>();
    }
}
