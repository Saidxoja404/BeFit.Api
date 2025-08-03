using BeFit.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Repositories.Repositories
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly MainContext _context;

        public WorkoutRepository(MainContext context)
        {
            _context = context;
        }

        public async Task<Workout?> GetByIdAsync(int id) =>
            await _context.Workouts.FindAsync(id);

        public async Task<IEnumerable<Workout>> GetAllAsync() =>
            await _context.Workouts.ToListAsync();

        public async Task AddAsync(Workout workout)
        {
            await _context.Workouts.AddAsync(workout);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Workout workout)
        {
            _context.Workouts.Update(workout);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.Workouts.FindAsync(id);
            if (item != null)
            {
                _context.Workouts.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
