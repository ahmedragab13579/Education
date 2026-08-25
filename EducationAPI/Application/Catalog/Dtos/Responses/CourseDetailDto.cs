using System;
using System.Collections.Generic;

namespace Application.Catalog.Dtos.Responses
{
    public class CourseDetailDto : CourseDto
    {
        public IReadOnlyCollection<LessonDto> Lessons { get; set; } = Array.Empty<LessonDto>();
    }
}
