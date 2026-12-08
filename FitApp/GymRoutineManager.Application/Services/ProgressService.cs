using GymRoutineManager.Application.Contracts;
using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Infrastructure.Repositories;

namespace GymRoutineManager.Application.Services
{
    public class ProgressService : IProgressService
    {
        private readonly IProgressRepository _repository;

        public ProgressService(IProgressRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Progress>> GetAllProgressAsync()
        {
            return await _repository.GetAllProgressAsync();
        }

        public async Task<List<Progress>> GetByExerciseIdAsync(int exerciseId)
        {
            return await _repository.GetByExerciseIdAsync(exerciseId);
        }

        public async Task<Progress> AddProgressAsync(Progress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            return await _repository.AddProgressAsync(progress);
        }

        public async Task<bool> UpdateProgressAsync(int id, Progress progress)
        {
            return await _repository.UpdateProgressAsync(id, progress);
        }

        public async Task<bool> DeleteProgressAsync(int id)
        {
            return await _repository.DeleteProgressAsync(id);
        }

        public async Task<Progress?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
