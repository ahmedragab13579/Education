using FluentValidation;

namespace Application.Auth.Commands.UpdateProfileImage
{
    public class UpdateProfileImageCommandValidator : AbstractValidator<UpdateProfileImageCommand>
    {
        public UpdateProfileImageCommandValidator()
        {
            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required.")
                .Must(f => f != null && f.Length > 0).WithMessage("File cannot be empty.");
        }
    }
}
