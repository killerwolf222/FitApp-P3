using GymRoutineManager.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymRoutineManager.Application.Contracts
{
    public interface IProgressService
    {
        Task<List<Progress>> GetAllProgressAsync();
        Task<List<Progress>> GetByExerciseIdAsync(int exerciseId);
        Task<Progress> AddProgressAsync(Progress progress);
        Task<bool> UpdateProgressAsync(int id, Progress progress);
        Task<bool> DeleteProgressAsync(int id);
        Task<Progress?> GetByIdAsync(int id);
    }
}
