using Application.Enrollments.Dtos.Responses;
using Domain.Results;
using MediatR;
using System;

namespace Application.Enrollments.Queries.GetLessonContent
{
    public record GetLessonContentQuery(Guid CourseId, Guid LessonId) : IRequest<Result<GetLessonContentDto>>;
}
