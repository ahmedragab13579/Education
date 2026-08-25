using Application.Catalog.Dtos.Responses;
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

namespace Application.Catalog.Queries.GetTopRatedCourses
{
    public class GetTopRatedCoursesQueryHandler : IRequestHandler<GetTopRatedCoursesQuery, Result<IReadOnlyCollection<CourseDto>>>
    {
        private readonly AppDbContext _context;

        public GetTopRatedCoursesQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyCollection<CourseDto>>> Handle(GetTopRatedCoursesQuery request, CancellationToken cancellationToken)
        {
            var count = request.Count <= 0 ? 5 : request.Count;

            var courses = await _context.Set<Course>()
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.Rating)
                .ThenByDescending(c => c.CreatedAt)
                .Take(count)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    ImageUrl = c.ImageUrl,
                    Rating = c.Rating,
                    InstructorName = c.InstructorName,
                    LessonCount = c.Lessons.Count,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyCollection<CourseDto>>.Success(AppMessageCodes.COURSES_RETRIEVED, courses.AsReadOnly());
        }
    }
}
