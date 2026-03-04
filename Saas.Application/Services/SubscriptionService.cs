using Saas.Application.Interfaces;
using Saas.Domain.Entities;

namespace Saas.Application.Services
{
    public class SubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IProcessedEventRepository _eventRepository;

        public SubscriptionService(
            ISubscriptionRepository subscriptionRepository,
            IProcessedEventRepository eventRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _eventRepository = eventRepository;
        }

        // ---------------- Stripe Event Helpers ----------------

        public async Task<bool> EventAlreadyProcessed(string eventId)
        {
            return await _eventRepository.HasEventBeenProcessed(eventId);
        }

        public async Task MarkEventAsProcessed(string eventId)
        {
            await _eventRepository.MarkEventAsProcessed(eventId);
        }

        // ---------------- Subscription CRUD ----------------

        public async Task CreateOrUpdate(string stripeSubscriptionId, string stripeCustomerId, DateTime currentPeriodEnd)
        {
            var sub = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);

            if (sub == null)
            {
                sub = new Subscription
                {
                    StripeSubscriptionId = stripeSubscriptionId,
                    StripeCustomerId = stripeCustomerId,
                    CurrentPeriodEnd = currentPeriodEnd,
                    Status = "active",
                    IsActive = true
                };
                await _subscriptionRepository.AddAsync(sub);
            }
            else
            {
                sub.CurrentPeriodEnd = currentPeriodEnd;
                sub.StripeCustomerId = stripeCustomerId;
                sub.Status = "active";
                sub.IsActive = true;
            }

            await _subscriptionRepository.SaveChangesAsync();
        }

        public async Task MarkAsActive(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "active";
                sub.IsActive = true;
                await _subscriptionRepository.SaveChangesAsync();
            }
        }

        public async Task MarkAsPastDue(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "past_due";
                sub.IsActive = false;
                await _subscriptionRepository.SaveChangesAsync();
            }
        }

        public async Task UpdatePlanFromStripe(string stripeSubscriptionId, string priceId)
        {
            var sub = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Plan = priceId;
                await _subscriptionRepository.SaveChangesAsync();
            }
        }

        public async Task CancelSubscription(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "canceled";
                sub.IsActive = false;
                await _subscriptionRepository.SaveChangesAsync();
            }
        }

        public async Task<Subscription?> GetAsync(string stripeSubscriptionId)
        {
            return await _subscriptionRepository.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
        }

        // ---------------- Helper Methods ----------------

        public async Task<Subscription?> GetByStripeCustomerIdAsync(string stripeCustomerId)
        {
            return await _subscriptionRepository.GetByStripeCustomerIdAsync(stripeCustomerId);
        }

        public async Task<string?> GetStripeSubscriptionIdByCustomerIdAsync(string stripeCustomerId)
        {
            var sub = await GetByStripeCustomerIdAsync(stripeCustomerId);
            return sub?.StripeSubscriptionId;
        }

        public async Task<bool> HasSubscriptionForCustomerAsync(string stripeCustomerId)
        {
            return await _subscriptionRepository.HasSubscriptionForCustomerAsync(stripeCustomerId);
        }
    }
}