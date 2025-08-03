using BeFit.DataAccess;
using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Repositories.Repositories
{
    public class MotivationQuoteRepository : IMotivationQuoteRepository
    {
        private readonly MainContext _context;
        private readonly Random _random = new();

        public MotivationQuoteRepository(MainContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MotivationQuote>> GetAllAsync() =>
            await _context.MotivationQuotes.ToListAsync();

        public async Task AddAsync(MotivationQuote quote)
        {
            await _context.MotivationQuotes.AddAsync(quote);
            await _context.SaveChangesAsync();
        }

        public async Task<MotivationQuote?> GetRandomQuoteAsync()
        {
            var quotes = await _context.MotivationQuotes.ToListAsync();
            if (!quotes.Any()) return null;
            int index = _random.Next(quotes.Count);
            return quotes[index];
        }
    }
}
