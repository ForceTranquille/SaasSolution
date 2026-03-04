using Saas.Domain.Entities;

namespace Saas.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetByTenant(Guid tenantId);

        Task<Customer?> GetById(Guid id, Guid tenantId);

        Task Add(Customer customer);

        Task SaveChanges();
    }
}