using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public class Cart
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastModified { get; private set; }

        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

        private Cart() { } // For EF Core

        public Cart(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));

            Id = Guid.NewGuid();
            UserId = userId;
            CreatedAt = DateTime.UtcNow;
            LastModified = DateTime.UtcNow;
        }

        public void AddItem(Guid courseId, decimal currentPrice)
        {
            if (courseId == Guid.Empty)
                throw new ArgumentException("CourseId cannot be empty.", nameof(courseId));

            if (_items.Any(i => i.CourseId == courseId))
                throw new InvalidOperationException("Course is already in the cart.");

            var item = new CartItem(Id, courseId, currentPrice);
            _items.Add(item);
            LastModified = DateTime.UtcNow;
        }

        public void RemoveItem(Guid courseId)
        {
            var item = _items.FirstOrDefault(i => i.CourseId == courseId);

            if (item == null)
                throw new InvalidOperationException("Course is not in the cart.");

            _items.Remove(item);
            LastModified = DateTime.UtcNow;
        }

        public void ClearItems()
        {
            _items.Clear();
            LastModified = DateTime.UtcNow;
        }

        public decimal GetTotalPrice()
        {
            return _items.Sum(i => i.Price);
        }
    }
}
