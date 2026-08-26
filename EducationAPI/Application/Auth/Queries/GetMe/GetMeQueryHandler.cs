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

namespace Application.Auth.Queries.GetMe
{
    public class GetMeQueryHandler : IRequestHandler<GetMeQuery, Result<GetMeResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserServices _currentUser;

        public GetMeQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUserServices currentUser)
        {
            _userManager = userManager;
            _currentUser = currentUser;
        }

        public async Task<Result<GetMeResponseDto>> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            var userId = request.UserId.HasValue && request.UserId.Value != Guid.Empty
                ? request.UserId.Value
                : _currentUser.UserId;

            if (userId == Guid.Empty)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.USER_NOT_FOUND, ErrorType.NotFound);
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

            return Result<GetMeResponseDto>.Success(AppMessageCodes.ME_SUCCESS, dto);
        }
    }
}
