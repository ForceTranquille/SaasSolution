using Saas.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Saas.Application.Interfaces
{
    public interface ISubscriptionRepository
    {
        Task AddAsync(Subscription sub);
        Task<Subscription?> GetByTenantIdAsync(Guid tenantId);
        Task<Subscription?> GetByStripeSubscriptionIdAsync(string stripeSubscriptionId);
        Task<Subscription?> GetByStripeCustomerIdAsync(string stripeCustomerId);
        Task<bool> HasSubscriptionForCustomerAsync(string stripeCustomerId);
        Task SaveChangesAsync();
    }
}