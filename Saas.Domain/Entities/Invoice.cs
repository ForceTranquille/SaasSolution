using Saas.Domain.Common;

namespace Saas.Domain.Entities;

public class Invoice : BaseEntity
{
    public Guid TenantId { get; set; }

    public Guid CustomerId { get; set; }

    public decimal Total { get; set; }

    public Customer? Customer { get; set; }

    public Tenant? Tenant { get; set; }

}