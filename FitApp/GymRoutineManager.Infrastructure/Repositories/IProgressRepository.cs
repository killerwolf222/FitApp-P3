using GymRoutineManager.Domain.Entities;

namespace GymRoutineManager.Infrastructure.Repositories
{
    public interface IProgressRepository
    {
        Task<List<Progress>> GetAllProgressAsync();
        Task<List<Progress>> GetByExerciseIdAsync(int exerciseId);
        Task<Progress> AddProgressAsync(Progress progress);
        Task<bool> UpdateProgressAsync(int id, Progress progress);
        Task<bool> DeleteProgressAsync(int id);
        Task<Progress?> GetByIdAsync(int id);
    }
}
