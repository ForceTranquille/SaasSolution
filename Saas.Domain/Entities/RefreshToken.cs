using System;

namespace Saas.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRevoked { get; set; } = false;
        public string? ReplacedByToken { get; set; }

        // Navigation property
        public User User { get; set; } = null!;

        public bool IsActive => !IsRevoked && DateTime.UtcNow <= ExpiresAt;
    }
}