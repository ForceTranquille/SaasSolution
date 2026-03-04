using Microsoft.EntityFrameworkCore;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;
using System;
using System.Threading.Tasks;

namespace Saas.Infrastructure.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _db;

        public SubscriptionRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Subscription sub)
        {
            await _db.Subscriptions.AddAsync(sub);
        }

        public async Task<Subscription?> GetByTenantIdAsync(Guid tenantId)
        {
            return await _db.Subscriptions.FirstOrDefaultAsync(s => s.TenantId == tenantId);
        }

        public async Task<Subscription?> GetByStripeSubscriptionIdAsync(string stripeSubscriptionId)
        {
            return await _db.Subscriptions.FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubscriptionId);
        }

        public async Task<Subscription?> GetByStripeCustomerIdAsync(string stripeCustomerId)
        {
            return await _db.Subscriptions.FirstOrDefaultAsync(s => s.StripeCustomerId == stripeCustomerId);
        }

        public async Task<bool> HasSubscriptionForCustomerAsync(string stripeCustomerId)
        {
            return await _db.Subscriptions.AnyAsync(s => s.StripeCustomerId == stripeCustomerId);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}