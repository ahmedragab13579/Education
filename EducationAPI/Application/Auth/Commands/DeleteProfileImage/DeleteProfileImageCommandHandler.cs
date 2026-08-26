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

namespace Application.Auth.Commands.DeleteProfileImage
{
    public class DeleteProfileImageCommandHandler : IRequestHandler<DeleteProfileImageCommand, Result<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserServices _currentUser;
        private readonly ICloudinaryService _cloudinaryService;

        public DeleteProfileImageCommandHandler(
            UserManager<ApplicationUser> userManager,
            ICurrentUserServices currentUser,
            ICloudinaryService cloudinaryService)
        {
            _userManager = userManager;
            _currentUser = currentUser;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Result<bool>> Handle(DeleteProfileImageCommand request, CancellationToken cancellationToken)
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

            if (!string.IsNullOrWhiteSpace(user.ImagePublicId))
            {
                await _cloudinaryService.RemoveImageAsync(user.ImagePublicId);
            }

            user.UpdateImage(string.Empty, string.Empty);
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return Result<bool>.Fail(AppMessageCodes.DATABASE_ERROR, ErrorType.Validation);
            }

            return Result<bool>.Success(AppMessageCodes.PROFILE_IMAGE_DELETED, true);
        }
    }
}
