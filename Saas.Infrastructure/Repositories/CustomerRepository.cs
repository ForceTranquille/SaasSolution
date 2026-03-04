using Microsoft.EntityFrameworkCore;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;

namespace Saas.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;

        public CustomerRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Customer>> GetByTenant(Guid tenantId)
        {
            return await _db.Customers
                .Where(c => c.TenantId == tenantId)
                .ToListAsync();
        }

        public async Task<Customer?> GetById(Guid id, Guid tenantId)
        {
            return await _db.Customers
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.TenantId == tenantId);
        }

        public async Task Add(Customer customer)
        {
            await _db.Customers.AddAsync(customer);
        }

        public async Task SaveChanges()
        {
            await _db.SaveChangesAsync();
        }
    }
}