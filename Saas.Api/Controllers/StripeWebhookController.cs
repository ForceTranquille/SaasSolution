using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.Text;
using Saas.Application.Services;
using System.Reflection;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/stripe/webhook")]
    public class StripeWebhookController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly Application.Services.SubscriptionService _subscriptionService;

        public StripeWebhookController(IConfiguration config, Application.Services.SubscriptionService subscriptionService)
        {
            _config = config;
            _subscriptionService = subscriptionService;

            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook()
        {
            Request.EnableBuffering();
            var json = await new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true).ReadToEndAsync();
            Request.Body.Position = 0;

            var signatureHeader = Request.Headers["Stripe-Signature"];

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signatureHeader,
                    _config["Stripe:WebhookSecret"],
                    throwOnApiVersionMismatch: false
                );

                // Idempotence
                if (await _subscriptionService.EventAlreadyProcessed(stripeEvent.Id))
                {
                    Console.WriteLine($"Event déjà traité: {stripeEvent.Id}");
                    return Ok();
                }

                // Gestion des événements
                switch (stripeEvent.Type)
                {
                    case EventTypes.CheckoutSessionCompleted:
                        await HandleCheckoutCompleted(stripeEvent);
                        break;

                    case EventTypes.InvoicePaid:
                        await HandleInvoicePaid(stripeEvent);
                        break;

                    case EventTypes.InvoicePaymentFailed:
                        await HandlePaymentFailed(stripeEvent);
                        break;

                    case EventTypes.CustomerSubscriptionDeleted:
                        await HandleSubscriptionDeleted(stripeEvent);
                        break;

                    case EventTypes.CustomerSubscriptionUpdated:
                        await HandleSubscriptionUpdated(stripeEvent);
                        break;

                    default:
                        Console.WriteLine($"Event Stripe non géré: {stripeEvent.Type}");
                        break;
                }

                await _subscriptionService.MarkEventAsProcessed(stripeEvent.Id);
                return Ok();
            }
            catch (StripeException e)
            {
                Console.WriteLine("Stripe error: " + e.Message);
                return BadRequest();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Webhook error: " + ex);
                return StatusCode(500);
            }
        }

        // ---------------- HANDLERS ----------------

        private async Task HandleCheckoutCompleted(Event stripeEvent)
        {
            var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
            if (session?.SubscriptionId == null || session.CustomerId == null) return;

            // Utiliser ExpiresAt si disponible, sinon DateTime.UtcNow
            var currentPeriodEnd = session.ExpiresAt != default(DateTime)
               ? session.ExpiresAt
               : DateTime.UtcNow;

            await _subscriptionService.CreateOrUpdate(
                session.SubscriptionId,
                session.CustomerId,
                currentPeriodEnd
            );

            Console.WriteLine($"Subscription activée: {session.SubscriptionId}");
        }

        private async Task HandleInvoicePaid(Event stripeEvent)
        {
            var invoice = stripeEvent.Data.Object as Stripe.Invoice;
            var stripeSubscriptionId = GetSubscriptionIdFromInvoice(invoice);
            if (string.IsNullOrEmpty(stripeSubscriptionId)) return;

            await _subscriptionService.MarkAsActive(stripeSubscriptionId);
            Console.WriteLine($"Invoice payée: {invoice?.Id}");
        }

        private async Task HandlePaymentFailed(Event stripeEvent)
        {
            var invoice = stripeEvent.Data.Object as Stripe.Invoice;
            var stripeSubscriptionId = GetSubscriptionIdFromInvoice(invoice);
            if (string.IsNullOrEmpty(stripeSubscriptionId)) return;

            await _subscriptionService.MarkAsPastDue(stripeSubscriptionId);
            Console.WriteLine($"Payment failed: {invoice?.Id}");
        }

        private async Task HandleSubscriptionDeleted(Event stripeEvent)
        {
            var subscription = stripeEvent.Data.Object as Stripe.Subscription;
            if (subscription?.Id == null) return;

            await _subscriptionService.CancelSubscription(subscription.Id);
            Console.WriteLine($"Subscription annulée: {subscription.Id}");
        }

        private async Task HandleSubscriptionUpdated(Event stripeEvent)
        {
            var subscription = stripeEvent.Data.Object as Stripe.Subscription;
            if (subscription?.Items?.Data == null || !subscription.Items.Data.Any()) return;

            var priceId = subscription.Items.Data.First().Price.Id;
            await _subscriptionService.UpdatePlanFromStripe(subscription.Id, priceId);

            Console.WriteLine($"Subscription updated: {subscription.Id} -> {priceId}");
        }

        // Helper: robustly obtain subscription id from an Invoice using reflection
        private string GetSubscriptionIdFromInvoice(Stripe.Invoice invoice)
        {
            if (invoice == null) return null;

            var type = invoice.GetType();
            var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

            // Try common property names
            var prop = type.GetProperty("SubscriptionId", flags) ?? type.GetProperty("Subscription", flags);
            if (prop == null) return null;

            var value = prop.GetValue(invoice);
            if (value == null) return null;

            if (value is string s) return s;

            // If the property is an object, try to read its Id property
            var idProp = value.GetType().GetProperty("Id", flags);
            if (idProp != null)
            {
                var idVal = idProp.GetValue(value);
                return idVal as string;
            }

            return null;
        }
    }
}