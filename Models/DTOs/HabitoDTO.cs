namespace Gestorhabitos.Models.DTOs
{
    /// <summary>
    /// DTO para mostrar información de un hábito
    /// </summary>
    public class HabitoDTO
    {
        public int HabitoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Frecuencia { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public bool Activo { get; set; }
        public int TotalRegistros { get; set; }
        public int RegistrosCompletados { get; set; }
        public double PorcentajeCumplimiento { get; set; }
    }
}
