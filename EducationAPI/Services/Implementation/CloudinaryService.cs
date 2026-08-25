using Application.Services;
using Application.Services.Constants;
using Application.Services.Interfaces;
using Application.Services.Settings;
using Application.Services.Validations;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Implementation.Cloudinary
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly CloudinaryDotNet.Cloudinary _cloudinary;

        public CloudinaryService(IOptions<CloudinarySettings> config)
        {
            var acc = new Account(
                config.Value.CloudName,
                config.Value.ApiKey,
                config.Value.ApiSecret
            );

            _cloudinary = new CloudinaryDotNet.Cloudinary(acc);
        }

        public async Task<Result<UploadImageResponse>> AddImageAsync(IFormFile file)
        {
            if (file == null)
            {
                return Result<UploadImageResponse>.Fail(AppMessageCodes.FILE_REQUIRED, ErrorType.Validation);
            }

            var validator = new CloudinaryFileValidator();
            var validationResult = validator.Validate(file);
            if (!validationResult.IsValid)
            {
                return Result<UploadImageResponse>.Fail(AppMessageCodes.UPLOAD_FAILED, ErrorType.Validation);
            }

            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = AppCloudinaryConstants.FolderName 
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                return Result<UploadImageResponse>.Fail(AppMessageCodes.UPLOAD_FAILED);
            }

            var response = new UploadImageResponse
            {
                PublicId = uploadResult.PublicId,
                Url = uploadResult.SecureUrl?.ToString()
            };

            return Result<UploadImageResponse>.Success(AppMessageCodes.UPLOAD_SUCCESS, response);
        }

        public async Task<Result<UploadImageResponse>> UpdateImageAsync(IFormFile file, string publicId)
        {
            if (!string.IsNullOrEmpty(publicId))
            {
                await RemoveImageAsync(publicId);
            }

            var addResult = await AddImageAsync(file);

            if (addResult.IsSuccess)
            {
                return Result<UploadImageResponse>.Success(AppMessageCodes.UPDATE_SUCCESS, addResult.Data);
            }

            return addResult;
        }

        public async Task<bool> RemoveImageAsync(string publicId)
        {
            if (string.IsNullOrEmpty(publicId))
                return false;

            var deleteParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);

            return result.Result == "ok";
        }
    }
}
