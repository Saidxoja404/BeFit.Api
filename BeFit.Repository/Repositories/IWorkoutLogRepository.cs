using BeFit.DataAccess.Entities;

namespace BeFit.Repositories.Repositories
{
    public interface IWorkoutLogRepository
    {
        Task<IEnumerable<WorkoutLog>> GetByUserIdAsync(Guid userId);
        Task AddAsync(WorkoutLog log);
    }
}
