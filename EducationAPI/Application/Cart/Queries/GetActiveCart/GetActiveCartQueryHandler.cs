using Application.Cart.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Cart.Queries.GetActiveCart
{
    public class GetActiveCartQueryHandler : IRequestHandler<GetActiveCartQuery, Result<CartDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public GetActiveCartQueryHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<CartDto>> Handle(GetActiveCartQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var cart = await _context.Set<Domain.Entities.Cart>()
                .AsNoTracking()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            // If no cart exists, return an empty cart DTO — not an error
            if (cart == null)
            {
                var emptyDto = new CartDto
                {
                    Id = Guid.Empty,
                    UserId = userId,
                    TotalPrice = 0,
                    Items = Array.Empty<CartItemDto>(),
                    CreatedAt = DateTime.UtcNow,
                    LastModified = DateTime.UtcNow
                };
                return Result<CartDto>.Success(AppMessageCodes.CART_RETRIEVED, emptyDto);
            }

            // Load course details for each cart item
            var courseIds = cart.Items.Select(i => i.CourseId).ToList();
            var courses = await _context.Set<Course>()
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Title, c.ImageUrl })
                .ToListAsync(cancellationToken);

            var itemDtos = cart.Items.Select(item =>
            {
                var course = courses.FirstOrDefault(c => c.Id == item.CourseId);
                return new CartItemDto
                {
                    Id = item.Id,
                    CourseId = item.CourseId,
                    CourseTitle = course?.Title ?? "Unknown Course",
                    CourseImageUrl = course?.ImageUrl ?? string.Empty,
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

            return Result<CartDto>.Success(AppMessageCodes.CART_RETRIEVED, cartDto);
        }
    }
}
