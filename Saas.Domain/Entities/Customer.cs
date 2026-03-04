using Saas.Domain.Common;

namespace Saas.Domain.Entities;

public class Customer : BaseEntity
{
    public Guid TenantId { get; set; }

    public string Name { get; set; } = default!;

    public string Email { get; set; } = default!;

    public Tenant? Tenant { get; set; }
}