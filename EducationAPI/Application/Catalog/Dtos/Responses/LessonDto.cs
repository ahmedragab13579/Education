using System;

namespace Application.Catalog.Dtos.Responses
{
    public class LessonDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public bool IsFreePreview { get; set; }
        public int Order { get; set; }
        public string? VideoUrl { get; set; }
        public string? Link { get; set; }
    }
}
