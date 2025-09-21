using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ApuestasDeportivasApp.Models;
using ApuestasDeportivasApp.Repositories;

namespace ApuestasDeportivasApp.Services
{
    public class ReportService
    {
        private readonly BetRepository _betRepository;
        private readonly BalanceRepository _balanceRepository;
        private readonly ILogger<ReportService> _logger;

        public ReportService(BetRepository betRepository, BalanceRepository balanceRepository, ILogger<ReportService> logger)
        {
            _betRepository = betRepository;
            _balanceRepository = balanceRepository;
            _logger = logger;
        }

        public async Task<Report> CreateReport(Guid userId)
        {
            try
            {
                var bets = await _betRepository.GetBetsByUserId(userId);
                var balance = await _balanceRepository.GetBalance(userId);

                var report = new Report
                {
                    UserId = userId,
                    TotalBets = bets.Count(),
                    TotalAmountBet = bets.Sum(b => b.Amount),
                    CurrentBalance = balance.Amount
                };

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating report for user {UserId}", userId);
                throw;
            }
        }
    }
}