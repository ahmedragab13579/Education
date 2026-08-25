using System;

namespace Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; private set; }
        public string Token { get; private set; } = string.Empty;
        public Guid UserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }

        public ApplicationUser? User { get; private set; }

        public bool IsRevoked => RevokedAt != null;
        public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiresAt;

        private RefreshToken() { } // For EF Core

        public RefreshToken(string token, Guid userId, DateTime expiresAt)
        {
            Token = token;
            UserId = userId;
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = expiresAt;
        }

        public void Revoke()
        {
            RevokedAt = DateTime.UtcNow;
        }
    }
}
