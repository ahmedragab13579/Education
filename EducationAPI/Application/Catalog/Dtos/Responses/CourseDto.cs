using System;
using System.Collections.Generic;

namespace Application.Catalog.Dtos.Responses
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public int LessonCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public IReadOnlyCollection<LessonDto> Lessons { get; set; } = Array.Empty<LessonDto>();
    }
}
