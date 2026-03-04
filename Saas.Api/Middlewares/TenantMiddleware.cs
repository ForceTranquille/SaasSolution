using Microsoft.AspNetCore.Http;
using Saas.Infrastructure.MultiTenancy;
using Saas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    public TenantMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, TenantProvider tenantProvider, AppDbContext db)
    {
        // Tenant par défaut
        Guid tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var headerTenantId)
            && Guid.TryParse(headerTenantId.FirstOrDefault(), out var parsedTenantId))
        {
            // Vérifier que le tenant existe
            if (await db.Tenants.AnyAsync(t => t.Id == parsedTenantId))
                tenantId = parsedTenantId;
            else
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Invalid TenantId");
                return;
            }
        }

        tenantProvider.SetTenantId(tenantId);
        context.Items["TenantId"] = tenantId;

        await _next(context);
    }
}