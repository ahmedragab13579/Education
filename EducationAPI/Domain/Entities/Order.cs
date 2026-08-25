using Domain.Enums;
using Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        private readonly List<object> _domainEvents = new();
        public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

        private Order() { } // For EF Core

        public Order(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));

            Id = Guid.NewGuid();
            UserId = userId;
            OrderDate = DateTime.UtcNow;
            Status = OrderStatus.Pending;
            TotalAmount = 0m;
        }

        public void AddItem(Guid courseId, string courseTitle, decimal purchasePrice)
        {
            if (Status == OrderStatus.Completed)
                throw new InvalidOperationException("Cannot modify a completed order.");

            var item = new OrderItem(Id, courseId, courseTitle, purchasePrice);
            _items.Add(item);
            TotalAmount = CalculateTotal();
        }

        public decimal CalculateTotal()
        {
            return _items.Sum(i => i.PurchasePrice);
        }

        public void CompleteOrder()
        {
            if (Status == OrderStatus.Completed)
                throw new InvalidOperationException("Order is already completed.");

            if (_items.Count == 0)
                throw new InvalidOperationException("Cannot complete an order with no items.");

            Status = OrderStatus.Completed;
            TotalAmount = CalculateTotal();

            var courseIds = _items.Select(i => i.CourseId).ToList().AsReadOnly();
            _domainEvents.Add(new OrderCompletedEvent(Id, UserId, courseIds));
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
