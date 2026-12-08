using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymRoutineManager.Infrastructure.Repositories
{
    public interface IExerciseRepository
    {
        Task AddAsync(Exercise exercise);
        Task<List<Exercise>> GetByRoutineIdAsync(int routineId);
        Task<Exercise?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }

    public class ExerciseRepository : IExerciseRepository
    {
        private readonly GymContext _context;

        public ExerciseRepository(GymContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Exercise exercise)
        {
            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Exercise>> GetByRoutineIdAsync(int routineId)
        {
            return await _context.Exercises
                .Where(e => e.RoutineId == routineId)
                .ToListAsync();
        }

        public async Task<Exercise?> GetByIdAsync(int id)
        {
            return await _context.Exercises.FindAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null) return false;

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
