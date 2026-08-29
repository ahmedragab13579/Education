using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Catalog.Commands.CreateCourse
{
    public record CreateCourseCommand(
        string Title,
        string Description,
        decimal Price,
        string InstructorName,
        string Category = "",
        string Link = "",
        IFormFile? ImageFile = null
    ) : IRequest<Result<CourseDto>>;
}
