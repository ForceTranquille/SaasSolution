using Microsoft.AspNetCore.Http;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;

namespace Saas.Application.Services
{

    public class InvoiceService
    {
        private readonly IInvoiceRepository _repository;

        public InvoiceService(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Invoice>> GetInvoices(HttpContext context)
        {
            var tenantId = (Guid)context.Items["TenantId"]!;

            return await _repository.GetByTenant(tenantId);
        }

        public async Task<Invoice> CreateInvoice(
            Guid tenantId,
            decimal total,
            Guid customerId)
        {
            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                CustomerId = customerId,
                Total = total,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(invoice);
            await _repository.SaveChangesAsync();

            return invoice;
        }
    }
}