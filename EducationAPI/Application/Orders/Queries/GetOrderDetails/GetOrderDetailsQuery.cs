using Application.Orders.Dtos.Responses;
using Domain.Results;
using MediatR;
using System;

namespace Application.Orders.Queries.GetOrderDetails
{
    public record GetOrderDetailsQuery(Guid OrderId) : IRequest<Result<OrderDetailDto>>;
}
