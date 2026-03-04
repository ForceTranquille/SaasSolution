using Saas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Saas.Application.Interfaces
{
    public interface ITenantRepository
    {
        Task<Tenant?> GetByIdAsync(Guid id);
        Task<IEnumerable<Tenant>> GetAllAsync();
        Task AddAsync(Tenant tenant);
        Task SaveChangesAsync();
    }
}