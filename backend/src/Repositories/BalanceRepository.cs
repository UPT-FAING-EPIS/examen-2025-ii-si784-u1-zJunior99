using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using apuestas_deportivas_app.Models;

namespace apuestas_deportivas_app.Repositories
{
    public class BalanceRepository
    {
        private readonly DbContext _context;

        public BalanceRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<Balance> GetBalanceAsync(int userId)
        {
            return await _context.Set<Balance>().FirstOrDefaultAsync(b => b.UserId == userId);
        }

        public async Task UpdateBalanceAsync(Balance balance)
        {
            _context.Set<Balance>().Update(balance);
            await _context.SaveChangesAsync();
        }

        public async Task AddBalanceAsync(Balance balance)
        {
            await _context.Set<Balance>().AddAsync(balance);
            await _context.SaveChangesAsync();
        }
    }
}