using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApuestasDeportivasApp.Models;
using ApuestasDeportivasApp.Services;

namespace ApuestasDeportivasApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BetsController : ControllerBase
    {
        private readonly BetService _betService;

        public BetsController(BetService betService)
        {
            _betService = betService;
        }

        [HttpPost]
        [Route("place")]
        public async Task<IActionResult> PlaceBet([FromBody] Bet bet)
        {
            if (bet == null || bet.Amount <= 0)
            {
                return BadRequest("Invalid bet data.");
            }

            var result = await _betService.CreateBet(bet);
            if (result)
            {
                return Ok("Bet placed successfully.");
            }

            return BadRequest("Failed to place bet.");
        }

        [HttpGet]
        [Route("{userId}")]
        public async Task<IActionResult> GetUserBets(string userId)
        {
            var bets = await _betService.GetBetsByUser(userId);
            if (bets == null || bets.Count == 0)
            {
                return NotFound("No bets found for this user.");
            }

            return Ok(bets);
        }
    }
}