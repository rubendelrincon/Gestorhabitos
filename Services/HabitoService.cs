using Gestorhabitos.Models.DTOs;
using Gestorhabitos.Models.Entities;
using Gestorhabitos.Repositories.Interfaces;
using Gestorhabitos.Services.Interfaces;

namespace Gestorhabitos.Services
{
    /// <summary>
    /// Implementación del servicio de Hábitos
    /// </summary>
    public class HabitoService : IHabitoService
    {
        private readonly IHabitoRepository _habitoRepository;
        private readonly IRegistroRepository _registroRepository;

        public HabitoService(IHabitoRepository habitoRepository, IRegistroRepository registroRepository)
        {
            _habitoRepository = habitoRepository;
            _registroRepository = registroRepository;
        }

        public async Task<IEnumerable<HabitoDTO>> GetHabitosByUserAsync(string userId)
        {
            var habitos = await _habitoRepository.GetHabitosByUserIdAsync(userId);
            var habitoDTOs = new List<HabitoDTO>();

            foreach (var habito in habitos)
            {
                var total = await _registroRepository.GetTotalRegistrosByHabitoAsync(habito.HabitoId);
                var completados = await _registroRepository.GetRegistrosCompletadosByHabitoAsync(habito.HabitoId);

                habitoDTOs.Add(new HabitoDTO
                {
                    HabitoId = habito.HabitoId,
                    Nombre = habito.Nombre,
                    Descripcion = habito.Descripcion,
                    Frecuencia = habito.Frecuencia,
                    FechaCreacion = habito.FechaCreacion,
                    Activo = habito.Activo,
                    TotalRegistros = total,
                    RegistrosCompletados = completados,
                    PorcentajeCumplimiento = total > 0 ? Math.Round((double)completados / total * 100, 2) : 0
                });
            }

            return habitoDTOs;
        }

        public async Task<HabitoDTO?> GetHabitoByIdAsync(int habitoId, string userId)
        {
            var habito = await _habitoRepository.GetHabitoByIdAsync(habitoId, userId);
            if (habito == null)
                return null;

            var total = await _registroRepository.GetTotalRegistrosByHabitoAsync(habito.HabitoId);
            var completados = await _registroRepository.GetRegistrosCompletadosByHabitoAsync(habito.HabitoId);

            return new HabitoDTO
            {
                HabitoId = habito.HabitoId,
                Nombre = habito.Nombre,
                Descripcion = habito.Descripcion,
                Frecuencia = habito.Frecuencia,
                FechaCreacion = habito.FechaCreacion,
                Activo = habito.Activo,
                TotalRegistros = total,
                RegistrosCompletados = completados,
                PorcentajeCumplimiento = total > 0 ? Math.Round((double)completados / total * 100, 2) : 0
            };
        }

        public async Task<HabitoDTO> CreateHabitoAsync(CrearHabitoDTO dto, string userId)
        {
            var habito = new Habito
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Frecuencia = dto.Frecuencia,
                UserId = userId,
                FechaCreacion = DateTime.Now,
                Activo = true
            };

            var habitoCreado = await _habitoRepository.CreateHabitoAsync(habito);

            return new HabitoDTO
            {
                HabitoId = habitoCreado.HabitoId,
                Nombre = habitoCreado.Nombre,
                Descripcion = habitoCreado.Descripcion,
                Frecuencia = habitoCreado.Frecuencia,
                FechaCreacion = habitoCreado.FechaCreacion,
                Activo = habitoCreado.Activo,
                TotalRegistros = 0,
                RegistrosCompletados = 0,
                PorcentajeCumplimiento = 0
            };
        }

        public async Task<bool> UpdateHabitoAsync(EditarHabitoDTO dto, string userId)
        {
            var habito = await _habitoRepository.GetHabitoByIdAsync(dto.HabitoId, userId);
            if (habito == null)
                return false;

            habito.Nombre = dto.Nombre;
            habito.Descripcion = dto.Descripcion;
            habito.Frecuencia = dto.Frecuencia;
            habito.Activo = dto.Activo;

            return await _habitoRepository.UpdateHabitoAsync(habito);
        }

        public async Task<bool> DeleteHabitoAsync(int habitoId, string userId)
        {
            return await _habitoRepository.DeleteHabitoAsync(habitoId, userId);
        }
    }
}
