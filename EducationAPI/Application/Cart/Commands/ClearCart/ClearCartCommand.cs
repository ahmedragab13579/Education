using Domain.Results;
using MediatR;

namespace Application.Cart.Commands.ClearCart
{
    public record ClearCartCommand() : IRequest<Result<bool>>;
}
