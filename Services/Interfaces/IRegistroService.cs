using Gestorhabitos.Models.DTOs;

namespace Gestorhabitos.Services.Interfaces
{
    /// <summary>
    /// Interfaz para el servicio de Registros
    /// </summary>
    public interface IRegistroService
    {
        Task<IEnumerable<RegistroDTO>> GetRegistrosByHabitoAsync(int habitoId, string userId);
        Task<RegistroDTO?> GetRegistroByIdAsync(int registroId, string userId);
        Task<RegistroDTO> CreateRegistroAsync(CrearRegistroDTO dto, string userId);
        Task<bool> UpdateRegistroAsync(int registroId, CrearRegistroDTO dto, string userId);
        Task<bool> DeleteRegistroAsync(int registroId, string userId);
        Task<bool> ToggleCompletadoAsync(int registroId, string userId);
    }
}
