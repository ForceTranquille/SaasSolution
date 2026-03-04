using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Saas.Api.Middlewares
{
    public class JwtTenantMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtTenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var tenantClaim = context.User.FindFirst("TenantId");
                if (tenantClaim != null)
                {
                    context.Items["TenantId"] = Guid.Parse(tenantClaim.Value);
                }

                var roleClaim = context.User.FindFirst(ClaimTypes.Role)
                                ?? context.User.FindFirst("Role");
                if (roleClaim != null)
                {
                    context.Items["Role"] = roleClaim.Value;
                }
            }

            await _next(context);
        }
    }
}