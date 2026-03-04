using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Saas.Application.Services;

namespace Saas.Api.Controllers;

[ApiController]
[Route("api/stripe")]
public class StripeController : ControllerBase
{
    private readonly StripeService _stripe;

    public StripeController(StripeService stripe)
    {
        _stripe = stripe;
    }

    [HttpPost("checkout")]
    [Authorize(Policy = "TenantAdminOrSuperAdmin")]
    public async Task<IActionResult> Checkout(string priceId)
    {
        var tenantId =
            (Guid)HttpContext.Items["TenantId"]!;

        var url =
            await _stripe.CreateCheckoutSession(
                tenantId,
                priceId);

        return Ok(new { url });
    }
}