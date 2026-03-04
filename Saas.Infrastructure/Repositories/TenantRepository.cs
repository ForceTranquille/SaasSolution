using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Saas.Infrastructure.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly AppDbContext _db;

        public TenantRepository(AppDbContext db) => _db = db;

        public async Task<Tenant?> GetByIdAsync(Guid id) =>
            await _db.Tenants.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<Tenant>> GetAllAsync() =>
            await _db.Tenants.ToListAsync();

        public async Task AddAsync(Tenant tenant) =>
            await _db.Tenants.AddAsync(tenant);

        public async Task SaveChangesAsync() =>
            await _db.SaveChangesAsync();
    }
}