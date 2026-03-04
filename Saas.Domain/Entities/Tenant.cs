using Saas.Domain.Common;

namespace Saas.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Domain { get; set; }

    public bool IsActive { get; set; } = true;
}