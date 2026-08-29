using System;

namespace Domain.Entities
{
    public class Lesson
    {
        public Guid Id { get; private set; }
        public Guid CourseId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public int DurationInMinutes { get; private set; }
        public string VideoUrl { get; private set; } = string.Empty;
        public string Link { get; private set; } = string.Empty;
        public int Order { get; private set; }
        public bool IsFreePreview { get; private set; }

        public Course? Course { get; private set; }

        private Lesson() { } // For EF Core

        public Lesson(Guid courseId, string title, int durationInMinutes, string videoUrl, bool isFreePreview = false, int order = 1, string link = "")
        {
            if (courseId == Guid.Empty)
                throw new ArgumentException("CourseId cannot be empty.", nameof(courseId));

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            if (durationInMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationInMinutes), "Duration must be greater than zero.");

            Id = Guid.NewGuid();
            CourseId = courseId;
            Title = title;
            DurationInMinutes = durationInMinutes;
            VideoUrl = videoUrl ?? string.Empty;
            Link = link ?? string.Empty;
            IsFreePreview = isFreePreview;
            Order = order;
        }

        public void Update(string title, int durationInMinutes, string videoUrl, bool isFreePreview, int order, string link = "")
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            if (durationInMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationInMinutes), "Duration must be greater than zero.");

            Title = title;
            DurationInMinutes = durationInMinutes;
            VideoUrl = videoUrl ?? string.Empty;
            Link = link ?? string.Empty;
            IsFreePreview = isFreePreview;
            Order = order;
        }
    }
}
