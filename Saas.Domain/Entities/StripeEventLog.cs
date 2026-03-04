using System;
using System.ComponentModel.DataAnnotations;

namespace Saas.Domain.Entities
{
    public class StripeEventLog
    {
        [Key]
        public string Id { get; set; } = null!;
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}