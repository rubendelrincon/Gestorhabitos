using Gestorhabitos.Models.Entities;

namespace Gestorhabitos.Repositories.Interfaces
{
    /// <summary>
    /// Interfaz para el repositorio de Hábitos
    /// </summary>
    public interface IHabitoRepository
    {
        Task<IEnumerable<Habito>> GetHabitosByUserIdAsync(string userId);
        Task<Habito?> GetHabitoByIdAsync(int habitoId, string userId);
        Task<Habito> CreateHabitoAsync(Habito habito);
        Task<bool> UpdateHabitoAsync(Habito habito);
        Task<bool> DeleteHabitoAsync(int habitoId, string userId);
        Task<bool> ExistsAsync(int habitoId, string userId);
    }
}
