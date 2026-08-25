using System;

namespace Application.Enrollments.Dtos.Responses
{
    public class MyCourseDto
    {
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseImageUrl { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
    }

    public class GetLessonContentDto
    {
        public Guid LessonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
    }
}
