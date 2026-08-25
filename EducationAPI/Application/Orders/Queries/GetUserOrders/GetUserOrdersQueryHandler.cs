using Application.Orders.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Orders.Queries.GetUserOrders
{
    public class GetUserOrdersQueryHandler : IRequestHandler<GetUserOrdersQuery, Result<IReadOnlyCollection<OrderSummaryDto>>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public GetUserOrdersQueryHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<IReadOnlyCollection<OrderSummaryDto>>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var orders = await _context.Set<Order>()
                .AsNoTracking()
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status.ToString(),
                    ItemCount = o.Items.Count
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<OrderSummaryDto>>.Success(AppMessageCodes.ORDERS_RETRIEVED, orders.AsReadOnly());
        }
    }
}
