using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using YourNamespace.Models; // Asegúrate de reemplazar 'YourNamespace' con el espacio de nombres correcto
using YourNamespace.Services; // Asegúrate de reemplazar 'YourNamespace' con el espacio de nombres correcto

namespace YourNamespace.Controllers // Asegúrate de reemplazar 'YourNamespace' con el espacio de nombres correcto
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.PasswordHash))
            {
                return BadRequest("Invalid user data.");
            }

            var result = await _authService.RegisterUser(user);
            if (result)
            {
                return Ok("User registered successfully.");
            }

            return BadRequest("User registration failed.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.PasswordHash))
            {
                return BadRequest("Invalid login data.");
            }

            var token = await _authService.ValidateUser(user);
            if (token != null)
            {
                return Ok(new { Token = token });
            }

            return Unauthorized("Invalid username or password.");
        }
    }
}