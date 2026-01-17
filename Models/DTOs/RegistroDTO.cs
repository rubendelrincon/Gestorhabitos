namespace Gestorhabitos.Models.DTOs
{
    /// <summary>
    /// DTO para mostrar información de un registro
    /// </summary>
    public class RegistroDTO
    {
        public int RegistroId { get; set; }
        public DateTime Fecha { get; set; }
        public bool Completado { get; set; }
        public string? Notas { get; set; }
        public int HabitoId { get; set; }
        public string? NombreHabito { get; set; }
    }
}
