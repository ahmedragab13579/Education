using System;

namespace Domain.Entities
{
    public class OrderItem
    {
        public Guid Id { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid CourseId { get; private set; }
        public string CourseTitle { get; private set; } = string.Empty;
        public decimal PurchasePrice { get; private set; }

        public Order? Order { get; private set; }

        private OrderItem() { } // For EF Core

        public OrderItem(Guid orderId, Guid courseId, string courseTitle, decimal purchasePrice)
        {
            if (orderId == Guid.Empty)
                throw new ArgumentException("OrderId cannot be empty.", nameof(orderId));

            if (courseId == Guid.Empty)
                throw new ArgumentException("CourseId cannot be empty.", nameof(courseId));

            if (string.IsNullOrWhiteSpace(courseTitle))
                throw new ArgumentException("CourseTitle cannot be empty.", nameof(courseTitle));

            if (purchasePrice < 0)
                throw new ArgumentOutOfRangeException(nameof(purchasePrice), "PurchasePrice cannot be negative.");

            Id = Guid.NewGuid();
            OrderId = orderId;
            CourseId = courseId;
            CourseTitle = courseTitle;
            PurchasePrice = purchasePrice;
        }
    }
}
