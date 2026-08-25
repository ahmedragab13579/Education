using Domain.Entities;
using System;
using System.Security.Claims;

namespace Application.Auth.Interfaces
{
    public interface IJwtProvider
    {
        (string Token, DateTime ExpiresAt) GenerateAccessToken(ApplicationUser user, string role);
        (string Token, DateTime ExpiresAt) GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
