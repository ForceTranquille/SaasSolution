using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Saas.Application.Services
{
    public class SubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepo;
        private readonly IProcessedEventRepository _eventRepo;

        public SubscriptionService(ISubscriptionRepository subscriptionRepo, IProcessedEventRepository eventRepo)
        {
            _subscriptionRepo = subscriptionRepo;
            _eventRepo = eventRepo;
        }

        // ---------------- Stripe Event Helpers ----------------

        public async Task<bool> EventAlreadyProcessed(string eventId)
        {
            return await _eventRepo.HasEventBeenProcessed(eventId);
        }

        public async Task MarkEventAsProcessed(string eventId)
        {
            await _eventRepo.MarkEventAsProcessed(eventId);
        }

        // ---------------- Subscription CRUD par Stripe ----------------

        public async Task CreateOrUpdate(string stripeSubscriptionId, string stripeCustomerId, DateTime currentPeriodEnd)
        {
            var sub = await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub == null)
            {
                sub = new Subscription
                {
                    Id = Guid.NewGuid(),
                    StripeSubscriptionId = stripeSubscriptionId,
                    StripeCustomerId = stripeCustomerId,
                    CurrentPeriodEnd = currentPeriodEnd,
                    Status = "active",
                    IsActive = true
                };
                await _subscriptionRepo.AddAsync(sub);
            }
            else
            {
                sub.CurrentPeriodEnd = currentPeriodEnd;
                sub.StripeCustomerId = stripeCustomerId;
                sub.Status = "active";
                sub.IsActive = true;
            }

            await _subscriptionRepo.SaveChangesAsync();
        }

        public async Task MarkAsActive(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "active";
                sub.IsActive = true;
                await _subscriptionRepo.SaveChangesAsync();
            }
        }

        public async Task MarkAsPastDue(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "past_due";
                sub.IsActive = false;
                await _subscriptionRepo.SaveChangesAsync();
            }
        }

        public async Task UpdatePlanFromStripe(string stripeSubscriptionId, string priceId)
        {
            var sub = await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Plan = priceId;
                await _subscriptionRepo.SaveChangesAsync();
            }
        }

        public async Task CancelSubscription(string stripeSubscriptionId)
        {
            var sub = await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
            if (sub != null)
            {
                sub.Status = "canceled";
                sub.IsActive = false;
                await _subscriptionRepo.SaveChangesAsync();
            }
        }

        public async Task<Subscription?> GetAsync(string stripeSubscriptionId)
        {
            return await _subscriptionRepo.GetByStripeSubscriptionIdAsync(stripeSubscriptionId);
        }
    }
}