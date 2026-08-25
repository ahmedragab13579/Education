using System;
using System.Collections.Generic;

namespace Application.Cart.Dtos.Responses
{
    public class CartItemDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class CartDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public IReadOnlyCollection<CartItemDto> Items { get; set; } = Array.Empty<CartItemDto>();
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
