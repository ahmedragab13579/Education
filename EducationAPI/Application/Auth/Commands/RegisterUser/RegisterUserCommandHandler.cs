using Application.Auth.Dtos.Responses;
using Application.Auth.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IJwtProvider _jwtProvider;

        public RegisterUserCommandHandler(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IJwtProvider jwtProvider)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<Result<AuthResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.EMAIL_ALREADY_REGISTERED, ErrorType.Conflict);
            }

            var user = new ApplicationUser(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Email
            );

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                return Result<AuthResponse>.Fail(AppMessageCodes.FAILED_TO_CREATE_USER, ErrorType.Validation);
            }

            const string defaultRole = "Student";
            if (!await _roleManager.RoleExistsAsync(defaultRole))
            {
                await _roleManager.CreateAsync(new ApplicationRole(defaultRole));
            }

            await _userManager.AddToRoleAsync(user, defaultRole);

            var (accessToken, accessExpires) = _jwtProvider.GenerateAccessToken(user, defaultRole);
            var (refreshToken, refreshExpires) = _jwtProvider.GenerateRefreshToken();

            user.AddRefreshToken(new Domain.Entities.RefreshToken(refreshToken, user.Id, refreshExpires));
            await _userManager.UpdateAsync(user);

            var response = new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = accessExpires,
                Role = defaultRole
            };

            return Result<AuthResponse>.Success(AppMessageCodes.REGISTER_SUCCESS, response);
        }
    }
}
