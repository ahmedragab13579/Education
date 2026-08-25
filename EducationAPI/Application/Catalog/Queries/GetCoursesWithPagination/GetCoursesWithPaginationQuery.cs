using Application.Catalog.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Catalog.Queries.GetCoursesWithPagination
{
    public record GetCoursesWithPaginationQuery(
        int Page = 1,
        int PageSize = 10,
        string? SearchTerm = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null
    ) : IRequest<Result<PagedResult<CourseDto>>>;
}
