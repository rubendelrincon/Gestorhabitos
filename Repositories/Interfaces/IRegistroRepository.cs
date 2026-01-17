using Gestorhabitos.Models.Entities;

namespace Gestorhabitos.Repositories.Interfaces
{
    /// <summary>
    /// Interfaz para el repositorio de Registros de Cumplimiento
    /// </summary>
    public interface IRegistroRepository
    {
        Task<IEnumerable<RegistroCumplimiento>> GetRegistrosByHabitoIdAsync(int habitoId);
        Task<RegistroCumplimiento?> GetRegistroByIdAsync(int registroId);
        Task<RegistroCumplimiento?> GetRegistroByHabitoAndFechaAsync(int habitoId, DateTime fecha);
        Task<RegistroCumplimiento> CreateRegistroAsync(RegistroCumplimiento registro);
        Task<bool> UpdateRegistroAsync(RegistroCumplimiento registro);
        Task<bool> DeleteRegistroAsync(int registroId);
        Task<int> GetTotalRegistrosByHabitoAsync(int habitoId);
        Task<int> GetRegistrosCompletadosByHabitoAsync(int habitoId);
    }
}
