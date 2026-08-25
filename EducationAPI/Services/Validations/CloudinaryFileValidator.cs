using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Validations
{
    public class CloudinaryFileValidator : AbstractValidator<IFormFile>
    {
        public CloudinaryFileValidator()
        {
            RuleFor(x => x.Length)
                .GreaterThan(0).WithMessage(AppMessageCodes.FILE_REQUIRED.ToString())
                .LessThanOrEqualTo(5 * 1024 * 1024).WithMessage(AppMessageCodes.UPLOAD_FAILED.ToString());

            RuleFor(x => x.ContentType)
                .Must(contentType => contentType != null && 
                    (contentType.Equals("image/jpeg", System.StringComparison.OrdinalIgnoreCase) ||
                     contentType.Equals("image/jpg", System.StringComparison.OrdinalIgnoreCase) ||
                     contentType.Equals("image/png", System.StringComparison.OrdinalIgnoreCase) ||
                     contentType.Equals("image/webp", System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage(AppMessageCodes.UPLOAD_FAILED.ToString());
        }
    }
}
