using Saas.Domain.Entities;
using System.Threading.Tasks;

namespace Saas.Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task AddAsync(RefreshToken token);
        Task SaveChangesAsync();

    }
}