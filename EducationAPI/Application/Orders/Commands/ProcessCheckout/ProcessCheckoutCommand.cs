using Application.Orders.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Orders.Commands.ProcessCheckout
{
    public record ProcessCheckoutCommand() : IRequest<Result<OrderDetailDto>>;
}
