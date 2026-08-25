using Application.Auth.Dtos.Responses;
using Application.Auth.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;

        public LoginCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.INVALID_CREDENTIALS, ErrorType.Unauthorized);
            }

            var isValidPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isValidPassword)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.INVALID_CREDENTIALS, ErrorType.Unauthorized);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Student";

            var (accessToken, accessExpires) = _jwtProvider.GenerateAccessToken(user, role);
            var (refreshToken, refreshExpires) = _jwtProvider.GenerateRefreshToken();

            user.AddRefreshToken(new Domain.Entities.RefreshToken(refreshToken, user.Id, refreshExpires));
            await _userManager.UpdateAsync(user);

            var response = new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = accessExpires,
                Role = role
            };

            return Result<AuthResponse>.Success(AppMessageCodes.LOGIN_SUCCESS, response);
        }
    }
}
