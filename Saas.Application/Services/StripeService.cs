using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace Saas.Application.Services;

public class StripeService
{
    private readonly string _secretKey;

    public StripeService(IConfiguration config)
    {
        _secretKey = config["Stripe:SecretKey"]!;
        StripeConfiguration.ApiKey = _secretKey;
    }

    public async Task<string> CreateCheckoutSession(
        Guid tenantId,
        string priceId)
    {
        var options = new SessionCreateOptions
        {
            Mode = "subscription",

            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    Price = priceId,
                    Quantity = 1
                }
            },

            SuccessUrl =
                $"https://localhost:5173/success?tenantId={tenantId}",

            CancelUrl =
                "https://localhost:5173/cancel",

            Metadata = new Dictionary<string, string>
            {
                { "TenantId", tenantId.ToString() }
            }
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        return session.Url!;
    }
}