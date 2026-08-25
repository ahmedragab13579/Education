using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string ImageUrl { get; private set; } = string.Empty;
        public string ImagePublicId { get; private set; } = string.Empty;

        private readonly List<RefreshToken> _refreshTokens = new();
        public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

        private ApplicationUser() : base() { }

        public ApplicationUser(string firstName, string lastName, string email, string userName) : base()
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserName = userName;
            ImageUrl = string.Empty;
            ImagePublicId = string.Empty;
        }

        public void UpdateName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public void UpdateImage(string imageUrl, string publicId)
        {
            ImageUrl = imageUrl ?? string.Empty;
            ImagePublicId = publicId ?? string.Empty;
        }

        public void AddRefreshToken(RefreshToken refreshToken)
        {
            _refreshTokens.Add(refreshToken);
        }

        public void RevokeRefreshToken(string token)
        {
            var refreshToken = _refreshTokens.FirstOrDefault(r => r.Token == token);
            refreshToken?.Revoke();
        }
    }
}
