using Microsoft.AspNetCore.Http;

namespace Application.Catalog.Dtos.Requests
{
    public record CreateCourseRequest(
        string Title,
        string Description,
        decimal Price,
        string InstructorName,
        IFormFile? ImageFile = null
    );

    public record UpdateCourseRequest(
        string Title,
        string Description,
        decimal Price,
        string InstructorName,
        IFormFile? ImageFile = null
    );

    public record AddLessonRequest(
        string Title,
        int DurationInMinutes,
        string VideoUrl,
        bool IsFreePreview = false,
        int Order = 1
    );
}
