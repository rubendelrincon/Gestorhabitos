using Gestorhabitos.Data;
using Gestorhabitos.Models.Entities;
using Gestorhabitos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gestorhabitos.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Hábitos
    /// </summary>
    public class HabitoRepository : IHabitoRepository
    {
        private readonly ApplicationDbContext _context;

        public HabitoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Habito>> GetHabitosByUserIdAsync(string userId)
        {
            return await _context.Habitos
                .Where(h => h.UserId == userId)
                .Include(h => h.RegistrosCumplimiento)
                .OrderByDescending(h => h.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Habito?> GetHabitoByIdAsync(int habitoId, string userId)
        {
            return await _context.Habitos
                .Include(h => h.RegistrosCumplimiento)
                .FirstOrDefaultAsync(h => h.HabitoId == habitoId && h.UserId == userId);
        }

        public async Task<Habito> CreateHabitoAsync(Habito habito)
        {
            _context.Habitos.Add(habito);
            await _context.SaveChangesAsync();
            return habito;
        }

        public async Task<bool> UpdateHabitoAsync(Habito habito)
        {
            _context.Habitos.Update(habito);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteHabitoAsync(int habitoId, string userId)
        {
            var habito = await GetHabitoByIdAsync(habitoId, userId);
            if (habito == null)
                return false;

            _context.Habitos.Remove(habito);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int habitoId, string userId)
        {
            return await _context.Habitos
                .AnyAsync(h => h.HabitoId == habitoId && h.UserId == userId);
        }
    }
}
