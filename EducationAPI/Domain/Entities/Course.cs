using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Course
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public string ImageUrl { get; private set; } = string.Empty;
        public string ImagePublicId { get; private set; } = string.Empty;
        public double Rating { get; private set; }
        public bool IsActive { get; private set; }
        public string InstructorName { get; private set; } = string.Empty;
        public string Category { get; private set; } = string.Empty;
        public string Link { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        private readonly List<Lesson> _lessons = new();
        public IReadOnlyCollection<Lesson> Lessons => _lessons.AsReadOnly();

        private Course() { } // For EF Core

        public Course(string title, string description, decimal price, string instructorName, string category = "", string link = "", string imageUrl = "", string imagePublicId = "")
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            if (string.IsNullOrWhiteSpace(instructorName))
                throw new ArgumentException("Instructor name cannot be empty.", nameof(instructorName));

            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Price = price;
            InstructorName = instructorName;
            Category = category ?? string.Empty;
            Link = link ?? string.Empty;
            ImageUrl = imageUrl ?? string.Empty;
            ImagePublicId = imagePublicId ?? string.Empty;
            Rating = 0.0;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string title, string description, string instructorName, string category = "", string link = "")
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            if (string.IsNullOrWhiteSpace(instructorName))
                throw new ArgumentException("Instructor name cannot be empty.", nameof(instructorName));

            Title = title;
            Description = description;
            InstructorName = instructorName;
            Category = category ?? string.Empty;
            Link = link ?? string.Empty;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(newPrice), "Price cannot be negative.");

            Price = newPrice;
        }

        public void UpdateImage(string imageUrl, string imagePublicId)
        {
            ImageUrl = imageUrl ?? string.Empty;
            ImagePublicId = imagePublicId ?? string.Empty;
        }

        public void UpdateRating(double rating)
        {
            if (rating < 0.0 || rating > 5.0)
                throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 0.0 and 5.0.");

            Rating = rating;
        }

        public void AddLesson(Lesson lesson)
        {
            if (lesson == null)
                throw new ArgumentNullException(nameof(lesson));

            _lessons.Add(lesson);
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
