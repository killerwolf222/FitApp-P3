using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymRoutineManager.Infrastructure.Repositories
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly GymContext _context;

        public ProgressRepository(GymContext context)
        {
            _context = context;
        }

        public async Task<List<Progress>> GetAllProgressAsync()
        {
            return await _context.Progresses.ToListAsync();
        }

        public async Task<List<Progress>> GetByExerciseIdAsync(int exerciseId)
        {
            return await _context.Progresses
                .Where(p => p.ExerciseId == exerciseId)
                .ToListAsync();
        }

        public async Task<Progress?> GetByIdAsync(int id)
        {
            return await _context.Progresses.FindAsync(id);
        }

        public async Task<Progress> AddProgressAsync(Progress progress)
        {
            _context.Progresses.Add(progress);
            await _context.SaveChangesAsync();
            return progress;
        }

        public async Task<bool> UpdateProgressAsync(int id, Progress progress)
        {
            var existing = await _context.Progresses.FindAsync(id);
            if (existing == null) return false;

            existing.Series = progress.Series;
            existing.Reps = progress.Reps;
            existing.ProgressValue = progress.ProgressValue;
            existing.Fecha = progress.Fecha;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProgressAsync(int id)
        {
            var existing = await _context.Progresses.FindAsync(id);
            if (existing == null) return false;

            _context.Progresses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
