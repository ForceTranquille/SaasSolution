using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Saas.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _db;
        public RefreshTokenRepository(AppDbContext db) => _db = db;

        public async Task<RefreshToken?> GetByTokenAsync(string token) =>
            await _db.Set<RefreshToken>()
                     .Include(rt => rt.User)
                     .FirstOrDefaultAsync(rt => rt.Token == token);

        public async Task AddAsync(RefreshToken token)
        {
            await _db.Set<RefreshToken>().AddAsync(token);
        }

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}