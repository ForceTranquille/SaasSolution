using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Saas.Domain.Entities;
using Saas.Application.Interfaces;

namespace Saas.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IRefreshTokenRepository _refreshRepo;
        private readonly string _jwtKey;

        public AuthService(IUserRepository userRepo, IRefreshTokenRepository refreshRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _refreshRepo = refreshRepo;
            _jwtKey = config["Jwt:Key"] ?? "SuperSecretKey123!";
        }

        // Login génère access + refresh token
        public async Task<(string AccessToken, string RefreshToken)?> LoginAsync(string email, string password)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null || user.PasswordHash != password) return null;

            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();

            await _refreshRepo.AddAsync(new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            });

            await _refreshRepo.SaveChangesAsync();
            return (accessToken, refreshToken);
        }

        // Refresh token rotation
        public async Task<(string AccessToken, string RefreshToken)?> RefreshAsync(string token)
        {
            var existingToken = await _refreshRepo.GetByTokenAsync(token);
            if (existingToken == null || !existingToken.IsActive) return null;

            // Révoquer le token existant
            existingToken.IsRevoked = true;

            // Générer un nouveau refresh token
            var newRefreshToken = GenerateRefreshToken();
            existingToken.ReplacedByToken = newRefreshToken;

            await _refreshRepo.AddAsync(new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = existingToken.UserId,
                Token = newRefreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            });

            await _refreshRepo.SaveChangesAsync();

            var accessToken = GenerateAccessToken(existingToken.User);
            return (accessToken, newRefreshToken);
        }

        private string GenerateAccessToken(User user)
        {
            var key = Encoding.UTF8.GetBytes(_jwtKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim("TenantId", user.TenantId.ToString()),
                    new Claim("Role", user.Role)
                }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken() => Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        public class LoginResponseDto
        {
            public string AccessToken { get; set; } = null!;
            public string RefreshToken { get; set; } = null!;
        }
        public async Task<bool> RevokeRefreshTokenAsync(string token)
        {
            var existingToken = await _refreshRepo.GetByTokenAsync(token);
            if (existingToken == null || !existingToken.IsActive) return false;

            existingToken.IsRevoked = true;
            await _refreshRepo.SaveChangesAsync();
            return true;
        }
    }
}