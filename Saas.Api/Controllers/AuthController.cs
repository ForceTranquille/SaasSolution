using Microsoft.AspNetCore.Mvc;
using Saas.Application.DTOs;
using Saas.Application.Services;
using System.Threading.Tasks;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService) => _authService = authService;

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var tokens = await _authService.LoginAsync(dto.Email, dto.Password);
            if (tokens == null) return Unauthorized();

            return Ok(new
            {
                accessToken = tokens.Value.AccessToken,
                refreshToken = tokens.Value.RefreshToken
            });
        }

        // ---------------- REFRESH ----------------
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto dto)
        {
            var newAccessToken = await _authService.RefreshAsync(dto.RefreshToken);
            if (newAccessToken == null) return Unauthorized();

            return Ok(new { accessToken = newAccessToken });
        }
    }
}