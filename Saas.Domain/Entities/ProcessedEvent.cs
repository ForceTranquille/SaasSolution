using System;

namespace Saas.Domain.Entities
{
    public class ProcessedEvent
    {
        public string Id { get; set; } = null!;  // Correspond à stripeEvent.Id
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}