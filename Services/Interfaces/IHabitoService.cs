using Gestorhabitos.Models.DTOs;

namespace Gestorhabitos.Services.Interfaces
{
    /// <summary>
    /// Interfaz para el servicio de Hábitos
    /// </summary>
    public interface IHabitoService
    {
        Task<IEnumerable<HabitoDTO>> GetHabitosByUserAsync(string userId);
        Task<HabitoDTO?> GetHabitoByIdAsync(int habitoId, string userId);
        Task<HabitoDTO> CreateHabitoAsync(CrearHabitoDTO dto, string userId);
        Task<bool> UpdateHabitoAsync(EditarHabitoDTO dto, string userId);
        Task<bool> DeleteHabitoAsync(int habitoId, string userId);
    }
}
