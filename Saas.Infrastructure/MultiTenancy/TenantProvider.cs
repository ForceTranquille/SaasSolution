namespace Saas.Infrastructure.MultiTenancy;

public class TenantProvider
{
    private Guid? _tenantId;

    public void SetTenantId(Guid tenantId) => _tenantId = tenantId;

    public Guid GetTenantId() => _tenantId ?? throw new Exception("Tenant not found");
}

    