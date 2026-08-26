using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.DeleteAccount
{
    public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand, Result<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserServices _currentUser;
        private readonly ICloudinaryService _cloudinaryService;

        public DeleteAccountCommandHandler(
            UserManager<ApplicationUser> userManager,
            ICurrentUserServices currentUser,
            ICloudinaryService cloudinaryService)
        {
            _userManager = userManager;
            _currentUser = currentUser;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Result<bool>> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == Guid.Empty)
            {
                return Result<bool>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<bool>.Fail(AppMessageCodes.USER_NOT_FOUND, ErrorType.NotFound);
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                return Result<bool>.Fail(AppMessageCodes.INVALID_CREDENTIALS, ErrorType.Validation);
            }

            if (!string.IsNullOrWhiteSpace(user.ImagePublicId))
            {
                await _cloudinaryService.RemoveImageAsync(user.ImagePublicId);
            }

            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                return Result<bool>.Fail(AppMessageCodes.DATABASE_ERROR, ErrorType.Validation);
            }

            return Result<bool>.Success(AppMessageCodes.ACCOUNT_DELETED, true);
        }
    }
}
