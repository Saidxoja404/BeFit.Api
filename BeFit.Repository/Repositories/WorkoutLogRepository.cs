using BeFit.DataAccess;
using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Repositories.Repositories
{
    public class WorkoutLogRepository : IWorkoutLogRepository
    {
        private readonly MainContext _context;

        public WorkoutLogRepository(MainContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkoutLog>> GetByUserIdAsync(Guid userId) =>
            await _context.WorkoutLogs
                          .Include(w => w.Workout)
                          .Where(w => w.UserId == userId)
                          .ToListAsync();

        public async Task AddAsync(WorkoutLog log)
        {
            await _context.WorkoutLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}
