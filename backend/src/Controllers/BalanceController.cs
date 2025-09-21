using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using YourNamespace.Services; // Asegúrate de usar el espacio de nombres correcto
using YourNamespace.Models; // Asegúrate de usar el espacio de nombres correcto

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BalanceController : ControllerBase
    {
        private readonly BalanceService _balanceService;

        public BalanceController(BalanceService balanceService)
        {
            _balanceService = balanceService;
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] Balance balance)
        {
            if (balance == null || balance.Amount <= 0)
            {
                return BadRequest("Invalid deposit amount.");
            }

            var result = await _balanceService.AddFunds(balance.UserId, balance.Amount);
            if (result)
            {
                return Ok("Deposit successful.");
            }

            return BadRequest("Deposit failed.");
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] Balance balance)
        {
            if (balance == null || balance.Amount <= 0)
            {
                return BadRequest("Invalid withdrawal amount.");
            }

            var result = await _balanceService.WithdrawFunds(balance.UserId, balance.Amount);
            if (result)
            {
                return Ok("Withdrawal successful.");
            }

            return BadRequest("Withdrawal failed.");
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetBalance(string userId)
        {
            var balance = await _balanceService.GetBalance(userId);
            if (balance == null)
            {
                return NotFound("Balance not found.");
            }

            return Ok(balance);
        }
    }
}