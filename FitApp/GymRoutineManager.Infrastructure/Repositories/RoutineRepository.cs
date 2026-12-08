using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymRoutineManager.Infrastructure.Repositories
{
    public interface IRoutineRepository
    {
        Task AddAsync(Routine routine);
        Task<List<Routine>> GetAllAsync();
        Task<Routine?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }

    public class RoutineRepository : IRoutineRepository
    {
        private readonly GymContext _context;

        public RoutineRepository(GymContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Routine routine)
        {
            _context.Routines.Add(routine);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Routine>> GetAllAsync()
        {
            return await _context.Routines
                .Include(r => r.Exercises) // incluir ejercicios relacionados
                .ToListAsync();
        }

        public async Task<Routine?> GetByIdAsync(int id)
        {
            return await _context.Routines
                .Include(r => r.Exercises)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var routine = await _context.Routines.FindAsync(id);
            if (routine == null) return false;

            _context.Routines.Remove(routine);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
