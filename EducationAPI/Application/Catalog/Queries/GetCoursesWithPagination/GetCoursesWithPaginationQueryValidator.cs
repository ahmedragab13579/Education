using FluentValidation;

namespace Application.Catalog.Queries.GetCoursesWithPagination
{
    public class GetCoursesWithPaginationQueryValidator : AbstractValidator<GetCoursesWithPaginationQuery>
    {
        public GetCoursesWithPaginationQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50).WithMessage("Page size must be between 1 and 50.");

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue)
                .WithMessage("Minimum price must be greater than or equal to zero.");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0).When(x => x.MaxPrice.HasValue)
                .WithMessage("Maximum price must be greater than or equal to zero.");
        }
    }
}
