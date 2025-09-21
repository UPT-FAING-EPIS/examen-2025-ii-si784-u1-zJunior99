using System.Collections.Generic;
using System.Threading.Tasks;
using apuestas_deportivas_app.Models;
using apuestas_deportivas_app.Repositories;

namespace apuestas_deportivas_app.Services
{
    public class BetService
    {
        private readonly BetRepository _betRepository;

        public BetService(BetRepository betRepository)
        {
            _betRepository = betRepository;
        }

        public async Task<Bet> CreateBet(Bet bet)
        {
            return await _betRepository.AddBet(bet);
        }

        public async Task<IEnumerable<Bet>> GetBetsByUser(int userId)
        {
            return await _betRepository.GetBetsByUserId(userId);
        }
    }
}