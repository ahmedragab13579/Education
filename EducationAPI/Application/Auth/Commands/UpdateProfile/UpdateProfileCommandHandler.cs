using Application.Auth.Dtos.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.UpdateProfile
{
    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result<GetMeResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserServices _currentUser;

        public UpdateProfileCommandHandler(
            UserManager<ApplicationUser> userManager,
            ICurrentUserServices currentUser)
        {
            _userManager = userManager;
            _currentUser = currentUser;
        }

        public async Task<Result<GetMeResponseDto>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.USER_NOT_FOUND, ErrorType.NotFound);
            }

            if (!string.Equals(user.UserName, request.UserName, StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _userManager.FindByNameAsync(request.UserName);
                if (existingUser != null && existingUser.Id != user.Id)
                {
                    return Result<GetMeResponseDto>.Fail(AppMessageCodes.USERNAME_ALREADY_TAKEN, ErrorType.Conflict);
                }

                var setUserNameResult = await _userManager.SetUserNameAsync(user, request.UserName);
                if (!setUserNameResult.Succeeded)
                {
                    return Result<GetMeResponseDto>.Fail(AppMessageCodes.DATABASE_ERROR, ErrorType.Validation);
                }
            }

            user.UpdateName(request.FirstName, request.LastName);
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.DATABASE_ERROR, ErrorType.Validation);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? _currentUser.Role;

            var dto = new GetMeResponseDto
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                ImageUrl = user.ImageUrl ?? string.Empty,
                Role = primaryRole,
                IsAuthenticated = true
            };

            return Result<GetMeResponseDto>.Success(AppMessageCodes.PROFILE_UPDATED, dto);
        }
    }
}
