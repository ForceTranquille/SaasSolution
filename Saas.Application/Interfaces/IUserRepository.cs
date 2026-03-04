using Saas.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Saas.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task AddAsync(User user);
    }
}