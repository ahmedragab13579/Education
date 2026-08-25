using Application.Orders.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Orders.Queries.GetOrderDetails
{
    public class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, Result<OrderDetailDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public GetOrderDetailsQueryHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<OrderDetailDto>> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
        {
            var order = await _context.Set<Order>()
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

            if (order == null)
            {
                return Result<OrderDetailDto>.Fail(AppMessageCodes.ORDER_NOT_FOUND, ErrorType.NotFound);
            }

            var userId = _currentUser.UserId;
            var role = _currentUser.Role;

            // Students can only view their own orders; Admins can view any order
            if (!string.Equals(role, "Admin", System.StringComparison.OrdinalIgnoreCase) && order.UserId != userId)
            {
                return Result<OrderDetailDto>.Fail(AppMessageCodes.ACCESS_DENIED_ORDER, ErrorType.Forbidden);
            }

            var dto = new OrderDetailDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                Items = order.Items.Select(i => new OrderItemDto
                {
                    CourseId = i.CourseId,
                    CourseTitle = i.CourseTitle,
                    PurchasePrice = i.PurchasePrice
                }).ToList().AsReadOnly()
            };

            return Result<OrderDetailDto>.Success(AppMessageCodes.ORDER_RETRIEVED, dto);
        }
    }
}
