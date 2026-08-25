using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Cart.Commands.ClearCart
{
    public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, Result<bool>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public ClearCartCommandHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var cart = await _context.Set<Domain.Entities.Cart>()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            if (cart == null)
            {
                return Result<bool>.Fail(AppMessageCodes.CART_NOT_FOUND, ErrorType.NotFound);
            }

            cart.ClearItems();
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(AppMessageCodes.CART_CLEARED, true);
        }
    }
}
