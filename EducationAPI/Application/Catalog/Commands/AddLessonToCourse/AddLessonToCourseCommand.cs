using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;
using System;

namespace Application.Catalog.Commands.AddLessonToCourse
{
    public record AddLessonToCourseCommand(
        Guid CourseId,
        string Title,
        int DurationInMinutes,
        string VideoUrl,
        string Link = "",
        bool IsFreePreview = false,
        int Order = 1
    ) : IRequest<Result<LessonDto>>;
}
