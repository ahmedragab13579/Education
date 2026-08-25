using FluentValidation;
using System;

namespace Application.Cart.Commands.AddItemToCart
{
    public class AddItemToCartCommandValidator : AbstractValidator<AddItemToCartCommand>
    {
        public AddItemToCartCommandValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.")
                .NotEqual(Guid.Empty).WithMessage("CourseId must be a valid GUID.");
        }
    }
}
