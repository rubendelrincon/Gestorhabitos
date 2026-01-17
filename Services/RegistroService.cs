using Gestorhabitos.Models.DTOs;
using Gestorhabitos.Models.Entities;
using Gestorhabitos.Repositories.Interfaces;
using Gestorhabitos.Services.Interfaces;

namespace Gestorhabitos.Services
{
    /// <summary>
    /// Implementación del servicio de Registros
    /// </summary>
    public class RegistroService : IRegistroService
    {
        private readonly IRegistroRepository _registroRepository;
        private readonly IHabitoRepository _habitoRepository;

        public RegistroService(IRegistroRepository registroRepository, IHabitoRepository habitoRepository)
        {
            _registroRepository = registroRepository;
            _habitoRepository = habitoRepository;
        }

        public async Task<IEnumerable<RegistroDTO>> GetRegistrosByHabitoAsync(int habitoId, string userId)
        {
            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(habitoId, userId))
                return Enumerable.Empty<RegistroDTO>();

            var registros = await _registroRepository.GetRegistrosByHabitoIdAsync(habitoId);
            return registros.Select(r => new RegistroDTO
            {
                RegistroId = r.RegistroId,
                Fecha = r.Fecha,
                Completado = r.Completado,
                Notas = r.Notas,
                HabitoId = r.HabitoId,
                NombreHabito = r.Habito?.Nombre
            });
        }

        public async Task<RegistroDTO?> GetRegistroByIdAsync(int registroId, string userId)
        {
            var registro = await _registroRepository.GetRegistroByIdAsync(registroId);
            if (registro == null || registro.Habito == null)
                return null;

            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(registro.HabitoId, userId))
                return null;

            return new RegistroDTO
            {
                RegistroId = registro.RegistroId,
                Fecha = registro.Fecha,
                Completado = registro.Completado,
                Notas = registro.Notas,
                HabitoId = registro.HabitoId,
                NombreHabito = registro.Habito.Nombre
            };
        }

        public async Task<RegistroDTO> CreateRegistroAsync(CrearRegistroDTO dto, string userId)
        {
            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(dto.HabitoId, userId))
                throw new UnauthorizedAccessException("No tienes permiso para crear registros en este hábito");

            // Verificar si ya existe un registro para esta fecha
            var registroExistente = await _registroRepository.GetRegistroByHabitoAndFechaAsync(dto.HabitoId, dto.Fecha);
            if (registroExistente != null)
                throw new InvalidOperationException("Ya existe un registro para esta fecha");

            var registro = new RegistroCumplimiento
            {
                HabitoId = dto.HabitoId,
                Fecha = dto.Fecha.Date,
                Completado = dto.Completado,
                Notas = dto.Notas
            };

            var registroCreado = await _registroRepository.CreateRegistroAsync(registro);
            var habito = await _habitoRepository.GetHabitoByIdAsync(dto.HabitoId, userId);

            return new RegistroDTO
            {
                RegistroId = registroCreado.RegistroId,
                Fecha = registroCreado.Fecha,
                Completado = registroCreado.Completado,
                Notas = registroCreado.Notas,
                HabitoId = registroCreado.HabitoId,
                NombreHabito = habito?.Nombre
            };
        }

        public async Task<bool> UpdateRegistroAsync(int registroId, CrearRegistroDTO dto, string userId)
        {
            var registro = await _registroRepository.GetRegistroByIdAsync(registroId);
            if (registro == null)
                return false;

            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(registro.HabitoId, userId))
                return false;

            registro.Fecha = dto.Fecha.Date;
            registro.Completado = dto.Completado;
            registro.Notas = dto.Notas;

            return await _registroRepository.UpdateRegistroAsync(registro);
        }

        public async Task<bool> DeleteRegistroAsync(int registroId, string userId)
        {
            var registro = await _registroRepository.GetRegistroByIdAsync(registroId);
            if (registro == null)
                return false;

            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(registro.HabitoId, userId))
                return false;

            return await _registroRepository.DeleteRegistroAsync(registroId);
        }

        public async Task<bool> ToggleCompletadoAsync(int registroId, string userId)
        {
            var registro = await _registroRepository.GetRegistroByIdAsync(registroId);
            if (registro == null)
                return false;

            // Verificar que el hábito pertenece al usuario
            if (!await _habitoRepository.ExistsAsync(registro.HabitoId, userId))
                return false;

            registro.Completado = !registro.Completado;
            return await _registroRepository.UpdateRegistroAsync(registro);
        }
    }
}
