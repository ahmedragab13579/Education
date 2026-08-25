using Application.Auth.Dtos.Responses;
using Application.Auth.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;

        public RefreshTokenCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var principal = _jwtProvider.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                              ?? principal.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.USER_NOT_FOUND, ErrorType.NotFound);
            }

            var existingRefreshToken = user.RefreshTokens.FirstOrDefault(r => r.Token == request.RefreshToken);
            if (existingRefreshToken == null)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.INVALID_REFRESH_TOKEN, ErrorType.Unauthorized);
            }

            if (existingRefreshToken.IsRevoked)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.REFRESH_TOKEN_REVOKED, ErrorType.Unauthorized);
            }

            if (existingRefreshToken.ExpiresAt < DateTime.UtcNow)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.REFRESH_TOKEN_EXPIRED, ErrorType.Unauthorized);
            }

            // Token Rotation: revoke used refresh token
            user.RevokeRefreshToken(request.RefreshToken);

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Student";

            var (newAccessToken, accessExpires) = _jwtProvider.GenerateAccessToken(user, role);
            var (newRefreshToken, refreshExpires) = _jwtProvider.GenerateRefreshToken();

            user.AddRefreshToken(new Domain.Entities.RefreshToken(newRefreshToken, user.Id, refreshExpires));
            await _userManager.UpdateAsync(user);

            var response = new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                AccessTokenExpiresAt = accessExpires,
                Role = role
            };

            return Result<AuthResponse>.Success(AppMessageCodes.REFRESH_TOKEN_SUCCESS, response);
        }
    }
}
