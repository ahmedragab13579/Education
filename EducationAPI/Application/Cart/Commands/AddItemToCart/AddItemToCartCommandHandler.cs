using Application.Cart.Dtos.Responses;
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

namespace Application.Cart.Commands.AddItemToCart
{
    public class AddItemToCartCommandHandler : IRequestHandler<AddItemToCartCommand, Result<CartDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public AddItemToCartCommandHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<CartDto>> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            // 1. Verify course exists and is active
            var course = await _context.Set<Course>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.IsActive, cancellationToken);

            if (course == null)
            {
                return Result<CartDto>.Fail(AppMessageCodes.COURSE_INACTIVE_OR_NOT_FOUND, ErrorType.NotFound);
            }

            // 2. Check enrollment (cross-feature guard)
            var isEnrolled = await _context.Set<Enrollment>()
                .AsNoTracking()
                .AnyAsync(e => e.UserId == userId && e.CourseId == request.CourseId && e.IsActive, cancellationToken);

            if (isEnrolled)
            {
                return Result<CartDto>.Fail(AppMessageCodes.COURSE_ALREADY_ENROLLED, ErrorType.Conflict);
            }

            // 3. Fetch or create cart
            var cart = await _context.Set<Domain.Entities.Cart>()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            if (cart == null)
            {
                cart = new Domain.Entities.Cart(userId);
                _context.Set<Domain.Entities.Cart>().Add(cart);
            }

            // 4. Domain AddItem — throws InvalidOperationException if already in cart
            try
            {
                cart.AddItem(request.CourseId, course.Price);
            }
            catch (InvalidOperationException)
            {
                return Result<CartDto>.Fail(AppMessageCodes.COURSE_ALREADY_IN_CART, ErrorType.Conflict);
            }

            await _context.SaveChangesAsync(cancellationToken);

            // 5. Build response DTO
            var courseIds = cart.Items.Select(i => i.CourseId).ToList();
            var courses = await _context.Set<Course>()
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Title, c.ImageUrl })
                .ToListAsync(cancellationToken);

            var itemDtos = cart.Items.Select(item =>
            {
                var c = courses.FirstOrDefault(x => x.Id == item.CourseId);
                return new CartItemDto
                {
                    Id = item.Id,
                    CourseId = item.CourseId,
                    CourseTitle = c?.Title ?? "Unknown Course",
                    CourseImageUrl = c?.ImageUrl ?? string.Empty,
                    Price = item.Price
                };
            }).ToList();

            var cartDto = new CartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                TotalPrice = cart.GetTotalPrice(),
                Items = itemDtos.AsReadOnly(),
                CreatedAt = cart.CreatedAt,
                LastModified = cart.LastModified
            };

            return Result<CartDto>.Success(AppMessageCodes.CART_ITEM_ADDED, cartDto);
        }
    }
}
