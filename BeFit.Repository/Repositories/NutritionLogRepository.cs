using BeFit.DataAccess;
using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Repositories.Repositories
{
    public class NutritionLogRepository : INutritionLogRepository
    {
        private readonly MainContext _context;

        public NutritionLogRepository(MainContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NutritionLog>> GetByUserIdAsync(Guid userId) =>
            await _context.NutritionLogs
                          .Where(n => n.UserId == userId)
                          .ToListAsync();

        public async Task AddAsync(NutritionLog log)
        {
            await _context.NutritionLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}
