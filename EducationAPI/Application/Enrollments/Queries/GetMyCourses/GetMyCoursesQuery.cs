using Application.Enrollments.Dtos.Responses;
using Domain.Results;
using MediatR;
using System.Collections.Generic;

namespace Application.Enrollments.Queries.GetMyCourses
{
    public record GetMyCoursesQuery() : IRequest<Result<IReadOnlyCollection<MyCourseDto>>>;
}
