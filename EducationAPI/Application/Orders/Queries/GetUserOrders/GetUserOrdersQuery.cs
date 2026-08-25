using Application.Orders.Dtos.Responses;
using Domain.Results;
using MediatR;
using System.Collections.Generic;

namespace Application.Orders.Queries.GetUserOrders
{
    public record GetUserOrdersQuery() : IRequest<Result<IReadOnlyCollection<OrderSummaryDto>>>;
}
