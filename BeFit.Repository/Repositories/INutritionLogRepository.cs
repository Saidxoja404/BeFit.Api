using BeFit.DataAccess.Entities;

namespace BeFit.Repositories.Repositories
{
    public interface INutritionLogRepository
    {
        Task<IEnumerable<NutritionLog>> GetByUserIdAsync(Guid userId);
        Task AddAsync(NutritionLog log);
    }
}
