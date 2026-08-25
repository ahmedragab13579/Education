using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;
using System.Collections.Generic;

namespace Application.Catalog.Queries.GetTopRatedCourses
{
    public record GetTopRatedCoursesQuery(
        int Count = 5
    ) : IRequest<Result<IReadOnlyCollection<CourseDto>>>;
}
