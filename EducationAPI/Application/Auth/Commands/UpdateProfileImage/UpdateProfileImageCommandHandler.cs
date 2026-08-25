using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Auth.Commands.UpdateProfileImage
{
    public class UpdateProfileImageCommandHandler : IRequestHandler<UpdateProfileImageCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserServices _currentUser;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateProfileImageCommandHandler(
            UserManager<ApplicationUser> userManager,
            ICurrentUserServices currentUser,
            ICloudinaryService cloudinaryService)
        {
            _userManager = userManager;
            _currentUser = currentUser;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Result<string>> Handle(UpdateProfileImageCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                return Result<string>.Fail(AppMessageCodes.USER_NOT_FOUND, ErrorType.NotFound);
            }

            Result<Application.Services.UploadImageResponse> uploadResult;

            if (!string.IsNullOrWhiteSpace(user.ImagePublicId))
            {
                uploadResult = await _cloudinaryService.UpdateImageAsync(request.File, user.ImagePublicId);
            }
            else
            {
                uploadResult = await _cloudinaryService.AddImageAsync(request.File);
            }

            if (!uploadResult.IsSuccess)
            {
                return Result<string>.Fail(uploadResult.Code, uploadResult.Error);
            }

            user.UpdateImage(uploadResult.Data?.Url ?? string.Empty, uploadResult.Data?.PublicId ?? string.Empty);
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return Result<string>.Fail(AppMessageCodes.DATABASE_ERROR, ErrorType.Validation);
            }

            return Result<string>.Success(AppMessageCodes.PROFILE_IMAGE_UPDATED, user.ImageUrl);
        }
    }
}
