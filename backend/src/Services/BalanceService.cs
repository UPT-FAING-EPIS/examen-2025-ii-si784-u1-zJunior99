using System;
using System.Threading.Tasks;
using YourNamespace.Models;
using YourNamespace.Repositories;

namespace YourNamespace.Services
{
    public class BalanceService
    {
        private readonly BalanceRepository _balanceRepository;

        public BalanceService(BalanceRepository balanceRepository)
        {
            _balanceRepository = balanceRepository;
        }

        public async Task<Balance> GetBalanceAsync(Guid userId)
        {
            return await _balanceRepository.GetBalance(userId);
        }

        public async Task<bool> AddFundsAsync(Guid userId, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            var balance = await _balanceRepository.GetBalance(userId);
            balance.Amount += amount;
            return await _balanceRepository.UpdateBalance(balance);
        }

        public async Task<bool> WithdrawFundsAsync(Guid userId, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            var balance = await _balanceRepository.GetBalance(userId);
            if (balance.Amount < amount)
                throw new InvalidOperationException("Insufficient funds.");

            balance.Amount -= amount;
            return await _balanceRepository.UpdateBalance(balance);
        }
    }
}