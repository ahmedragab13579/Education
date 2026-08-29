using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;

namespace Application.Catalog.Commands.UpdateCourse
{
    public record UpdateCourseCommand(
        Guid Id,
        string Title,
        string Description,
        decimal Price,
        string InstructorName,
        string Category = "",
        string Link = "",
        IFormFile? ImageFile = null
    ) : IRequest<Result<CourseDto>>;
}
