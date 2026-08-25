using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;
using System;

namespace Application.Catalog.Queries.GetCourseById
{
    public record GetCourseByIdQuery(
        Guid Id
    ) : IRequest<Result<CourseDetailDto>>;
}
