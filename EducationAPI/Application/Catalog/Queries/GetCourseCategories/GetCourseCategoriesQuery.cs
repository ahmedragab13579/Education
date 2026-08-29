using Domain.Results;
using MediatR;
using System.Collections.Generic;

namespace Application.Catalog.Queries.GetCourseCategories
{
    public record GetCourseCategoriesQuery() : IRequest<Result<IReadOnlyCollection<string>>>;
}
