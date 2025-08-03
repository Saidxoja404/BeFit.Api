using BeFit.DataAccess.Entities;

namespace BeFit.Repositories.Repositories
{
    public interface IMotivationQuoteRepository
    {
        Task<MotivationQuote?> GetRandomQuoteAsync();
        Task<IEnumerable<MotivationQuote>> GetAllAsync();
        Task AddAsync(MotivationQuote quote);
    }
}
