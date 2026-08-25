using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Cart.Commands.RemoveItemFromCart
{
    public class RemoveItemFromCartCommandHandler : IRequestHandler<RemoveItemFromCartCommand, Result<bool>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public RemoveItemFromCartCommandHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(RemoveItemFromCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var cart = await _context.Set<Domain.Entities.Cart>()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            if (cart == null)
            {
                return Result<bool>.Fail(AppMessageCodes.CART_NOT_FOUND, ErrorType.NotFound);
            }

            try
            {
                cart.RemoveItem(request.CourseId);
            }
            catch (InvalidOperationException)
            {
                return Result<bool>.Fail(AppMessageCodes.CART_ITEM_NOT_FOUND, ErrorType.NotFound);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(AppMessageCodes.CART_ITEM_REMOVED, true);
        }
    }
}
