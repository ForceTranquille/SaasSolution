using Microsoft.AspNetCore.Http;
using Saas.Application.DTOs;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;

namespace Saas.Application.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IHttpContextAccessor _httpContext;
        public CustomerService(ICustomerRepository repository, IHttpContextAccessor httpContext)
        {
            _repository = repository;
            _httpContext= httpContext;
        }

        public async Task<List<CustomerDto>> GetCustomers()
        {
            var tenantId = (Guid?)_httpContext.HttpContext?.Items["TenantId"];
            if (tenantId == null) return new List<CustomerDto>();

            var customers = await _repository.GetByTenant(tenantId.Value);
            return customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email
            }).ToList();
        }

        public async Task<CustomerDto> CreateCustomer(CreateCustomerDto dto)
        {
            var tenantId = (Guid)_httpContext.HttpContext!.Items["TenantId"]!;

            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = dto.Name,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.Add(customer);
            await _repository.SaveChanges();

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email
            };
        }
    }
}