using Microsoft.AspNetCore.Mvc;
using Saas.Application.DTOs;
using Saas.Application.Services;
using System.Threading.Tasks;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AuthService _authService;

        public UserController(AuthService authService)
        {
            _authService = authService;
        }

        // ================= LOGIN =================
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto dto)
        {
            var tokens = await _authService.LoginAsync(dto.Email, dto.Password);
            if (tokens == null) return Unauthorized();

            return Ok(new LoginResponseDto
            {
                AccessToken = tokens.Value.AccessToken,
                RefreshToken = tokens.Value.RefreshToken
            });
        }

        // ================= REFRESH TOKEN =================
        [HttpPost("refresh")]
        public async Task<ActionResult<LoginResponseDto>> Refresh([FromBody] RefreshDto dto)
        {
            var tokens = await _authService.RefreshAsync(dto.RefreshToken);
            if (tokens == null) return Unauthorized();

            return Ok(new LoginResponseDto
            {
                AccessToken = tokens.Value.AccessToken,
                RefreshToken = tokens.Value.RefreshToken
            });
        }

        // ================= LOGOUT =================
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshDto dto)
        {
            var revoked = await _authService.RevokeRefreshTokenAsync(dto.RefreshToken);
            if (!revoked) return NotFound();

            return NoContent();
        }

        [HttpGet("me")]
        public ActionResult GetMe()
        {
            var tenantId = HttpContext.Items["TenantId"] as Guid?;
            var role = HttpContext.Items["Role"] as string;

            return Ok(new { TenantId = tenantId, Role = role });
        }
    }
}