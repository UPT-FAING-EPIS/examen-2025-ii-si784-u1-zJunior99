using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using apuestas_deportivas_app.Models;

namespace apuestas_deportivas_app.Repositories
{
    public class BetRepository
    {
        private readonly AppDbContext _context;

        public BetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Bet> AddBetAsync(Bet bet)
        {
            _context.Bets.Add(bet);
            await _context.SaveChangesAsync();
            return bet;
        }

        public async Task<List<Bet>> GetBetsByUserIdAsync(int userId)
        {
            return await _context.Bets
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }
    }
}