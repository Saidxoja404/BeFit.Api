using BeFit.

namespace BeFit.Repositories.Repositories
{
    public interface IWorkoutRepository 
    {
        Task<Workout?> GetByIdAsync(int id);
        Task<IEnumerable<Workout>> GetAllAsync();
        Task AddAsync(Workout workout);
        Task UpdateAsync(Workout workout);
        Task DeleteAsync(int id);
    }
}
    