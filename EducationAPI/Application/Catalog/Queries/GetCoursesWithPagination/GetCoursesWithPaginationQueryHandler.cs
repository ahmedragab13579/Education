using Application.Catalog.Dtos.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Queries.GetCoursesWithPagination
{
    public class GetCoursesWithPaginationQueryHandler : IRequestHandler<GetCoursesWithPaginationQuery, Result<PagedResult<CourseDto>>>
    {
        private readonly AppDbContext _context;

        public GetCoursesWithPaginationQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PagedResult<CourseDto>>> Handle(GetCoursesWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Set<Course>()
                .AsNoTracking()
                .Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(term) || c.Description.ToLower().Contains(term));
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(c => c.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(c => c.Price <= request.MaxPrice.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var courses = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    ImageUrl = c.ImageUrl,
                    Rating = c.Rating,
                    InstructorName = c.InstructorName,
                    Category = c.Category,
                    Link = c.Link,
                    LessonCount = c.Lessons.Count(),
                    CreatedAt = c.CreatedAt,
                    Lessons = c.Lessons
                        .OrderBy(l => l.Order)
                        .Select(l => new LessonDto
                        {
                            Id = l.Id,
                            CourseId = l.CourseId,
                            Title = l.Title,
                            DurationInMinutes = l.DurationInMinutes,
                            IsFreePreview = l.IsFreePreview,
                            Order = l.Order,
                            VideoUrl = null,
                            Link = l.Link
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<CourseDto>(courses, totalCount, request.Page, request.PageSize);

            return Result<PagedResult<CourseDto>>.Success(AppMessageCodes.COURSES_RETRIEVED, pagedResult);
        }
    }
}
