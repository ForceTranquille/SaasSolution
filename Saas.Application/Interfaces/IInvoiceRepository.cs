using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Saas.Domain.Entities;

namespace Saas.Application.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<List<Invoice>> GetByTenant(Guid tenantId);

        Task AddAsync(Invoice invoice);

        Task SaveChangesAsync();
    }
}