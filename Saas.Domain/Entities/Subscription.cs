using System;
using System.Collections.Generic;
using System.Text;

namespace Saas.Domain.Entities
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        public string Plan { get; set; } = "Free";
        public string? StripeSubscriptionId { get; set; } // ✅ Utilisé pour stocker l'ID Stripe
        public string? StripeCustomerId { get; set; }

        public string Status { get; set; } = "Active";
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CurrentPeriodEnd { get; set; }
        public bool IsActive { get; set; } = true;
        public Tenant Tenant { get; set; } = null!;
        public DateTime? ExpiresAt { get; set; }
    }
}