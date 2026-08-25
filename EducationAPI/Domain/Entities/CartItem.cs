using System;

namespace Domain.Entities
{
    public class CartItem
    {
        public Guid Id { get; private set; }
        public Guid CartId { get; private set; }
        public Guid CourseId { get; private set; }
        public decimal Price { get; private set; }

        public Cart? Cart { get; private set; }

        private CartItem() { } // For EF Core

        public CartItem(Guid cartId, Guid courseId, decimal price)
        {
            if (cartId == Guid.Empty)
                throw new ArgumentException("CartId cannot be empty.", nameof(cartId));

            if (courseId == Guid.Empty)
                throw new ArgumentException("CourseId cannot be empty.", nameof(courseId));

            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

            Id = Guid.NewGuid();
            CartId = cartId;
            CourseId = courseId;
            Price = price;
        }
    }
}
