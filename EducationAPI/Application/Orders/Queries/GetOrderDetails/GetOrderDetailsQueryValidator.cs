using FluentValidation;
using System;

namespace Application.Orders.Queries.GetOrderDetails
{
    public class GetOrderDetailsQueryValidator : AbstractValidator<GetOrderDetailsQuery>
    {
        public GetOrderDetailsQueryValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEmpty().WithMessage("OrderId is required.")
                .NotEqual(Guid.Empty).WithMessage("OrderId must be a valid GUID.");
        }
    }
}
