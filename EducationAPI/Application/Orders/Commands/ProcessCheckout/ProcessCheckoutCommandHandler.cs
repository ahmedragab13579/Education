using Application.Orders.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Orders.Commands.ProcessCheckout
{
    public class ProcessCheckoutCommandHandler : IRequestHandler<ProcessCheckoutCommand, Result<OrderDetailDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;
        private readonly IPublisher _publisher;

        public ProcessCheckoutCommandHandler(
            AppDbContext context,
            ICurrentUserServices currentUser,
            IPublisher publisher)
        {
            _context = context;
            _currentUser = currentUser;
            _publisher = publisher;
        }

        public async Task<Result<OrderDetailDto>> Handle(ProcessCheckoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // 1. Fetch user's cart
                var cart = await _context.Set<Domain.Entities.Cart>()
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

                if (cart == null)
                {
                    return Result<OrderDetailDto>.Fail(AppMessageCodes.CART_NOT_FOUND, ErrorType.NotFound);
                }

                if (cart.Items.Count == 0)
                {
                    return Result<OrderDetailDto>.Fail(AppMessageCodes.CART_IS_EMPTY, ErrorType.Validation);
                }

                // 2. Fetch course titles for snapshots
                var courseIds = cart.Items.Select(i => i.CourseId).ToList();
                var courses = await _context.Set<Course>()
                    .AsNoTracking()
                    .Where(c => courseIds.Contains(c.Id))
                    .Select(c => new { c.Id, c.Title })
                    .ToListAsync(cancellationToken);

                // 3. Create and populate Order
                var order = new Order(userId);
                foreach (var cartItem in cart.Items)
                {
                    var course = courses.FirstOrDefault(c => c.Id == cartItem.CourseId);
                    var title = course?.Title ?? "Course";
                    order.AddItem(cartItem.CourseId, title, cartItem.Price);
                }

                // 4. Mark Order as completed (raises OrderCompletedEvent)
                order.CompleteOrder();

                _context.Set<Order>().Add(order);

                // 5. Clear Cart items
                cart.ClearItems();

                // 6. Save DB changes
                await _context.SaveChangesAsync(cancellationToken);

                // 7. Dispatch domain events
                foreach (var domainEvent in order.DomainEvents)
                {
                    if (domainEvent is INotification notification)
                    {
                        await _publisher.Publish(notification, cancellationToken);
                    }
                }
                order.ClearDomainEvents();

                // 8. Commit atomic transaction
                await transaction.CommitAsync(cancellationToken);

                // 9. Return invoice response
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

                return Result<OrderDetailDto>.Success(AppMessageCodes.CHECKOUT_SUCCESS, dto);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result<OrderDetailDto>.Fail(AppMessageCodes.CHECKOUT_FAILED, ErrorType.Failure);
            }
        }
    }
}
