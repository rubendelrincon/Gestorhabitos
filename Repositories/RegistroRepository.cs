using Gestorhabitos.Data;
using Gestorhabitos.Models.Entities;
using Gestorhabitos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gestorhabitos.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Registros de Cumplimiento
    /// </summary>
    public class RegistroRepository : IRegistroRepository
    {
        private readonly ApplicationDbContext _context;

        public RegistroRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RegistroCumplimiento>> GetRegistrosByHabitoIdAsync(int habitoId)
        {
            return await _context.RegistrosCumplimiento
                .Where(r => r.HabitoId == habitoId)
                .OrderByDescending(r => r.Fecha)
                .ToListAsync();
        }

        public async Task<RegistroCumplimiento?> GetRegistroByIdAsync(int registroId)
        {
            return await _context.RegistrosCumplimiento
                .Include(r => r.Habito)
                .FirstOrDefaultAsync(r => r.RegistroId == registroId);
        }

        public async Task<RegistroCumplimiento?> GetRegistroByHabitoAndFechaAsync(int habitoId, DateTime fecha)
        {
            return await _context.RegistrosCumplimiento
                .FirstOrDefaultAsync(r => r.HabitoId == habitoId && r.Fecha.Date == fecha.Date);
        }

        public async Task<RegistroCumplimiento> CreateRegistroAsync(RegistroCumplimiento registro)
        {
            _context.RegistrosCumplimiento.Add(registro);
            await _context.SaveChangesAsync();
            return registro;
        }

        public async Task<bool> UpdateRegistroAsync(RegistroCumplimiento registro)
        {
            _context.RegistrosCumplimiento.Update(registro);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteRegistroAsync(int registroId)
        {
            var registro = await GetRegistroByIdAsync(registroId);
            if (registro == null)
                return false;

            _context.RegistrosCumplimiento.Remove(registro);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<int> GetTotalRegistrosByHabitoAsync(int habitoId)
        {
            return await _context.RegistrosCumplimiento
                .CountAsync(r => r.HabitoId == habitoId);
        }

        public async Task<int> GetRegistrosCompletadosByHabitoAsync(int habitoId)
        {
            return await _context.RegistrosCumplimiento
                .CountAsync(r => r.HabitoId == habitoId && r.Completado);
        }
    }
}
