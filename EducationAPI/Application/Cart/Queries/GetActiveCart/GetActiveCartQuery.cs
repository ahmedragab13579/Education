using Application.Cart.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Cart.Queries.GetActiveCart
{
    public record GetActiveCartQuery() : IRequest<Result<CartDto>>;
}
