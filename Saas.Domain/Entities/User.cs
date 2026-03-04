using Saas.Domain.Common;

namespace Saas.Domain.Entities;

public class User : BaseEntity
{
    public Guid TenantId { get; set; }

    public string Email { get; set; } = default!;

    public string PasswordHash { get; set; } = default!;

    public string Role { get; set; } = "User";

    public Tenant? Tenant { get; set; }
}