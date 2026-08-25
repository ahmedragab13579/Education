using Domain.Results;
using MediatR;
using System;

namespace Application.Cart.Commands.RemoveItemFromCart
{
    public record RemoveItemFromCartCommand(Guid CourseId) : IRequest<Result<bool>>;
}
