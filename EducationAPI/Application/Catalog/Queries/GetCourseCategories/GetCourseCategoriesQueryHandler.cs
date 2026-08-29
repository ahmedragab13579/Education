using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Queries.GetCourseCategories
{
    public class GetCourseCategoriesQueryHandler : IRequestHandler<GetCourseCategoriesQuery, Result<IReadOnlyCollection<string>>>
    {
        private readonly AppDbContext _context;

        public GetCourseCategoriesQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<string>>> Handle(GetCourseCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _context.Set<Course>()
                .AsNoTracking()
                .Where(c => c.IsActive && !string.IsNullOrWhiteSpace(c.Category))
                .Select(c => c.Category)
                .Distinct()
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<string>>.Success(AppMessageCodes.COURSES_RETRIEVED, categories.AsReadOnly());
        }
    }
}
