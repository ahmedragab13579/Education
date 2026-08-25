using Application.Catalog.Dtos.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Queries.GetCourseById
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Result<CourseDetailDto>>
    {
        private readonly AppDbContext _context;

        public GetCourseByIdQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<CourseDetailDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var course = await _context.Set<Course>()
                .AsNoTracking()
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.IsActive, cancellationToken);

            if (course == null)
            {
                return Result<CourseDetailDto>.Fail(AppMessageCodes.COURSE_NOT_FOUND, ErrorType.NotFound);
            }

            var lessonDtos = course.Lessons
                .OrderBy(l => l.Order)
                .Select(l => new LessonDto
                {
                    Id = l.Id,
                    CourseId = l.CourseId,
                    Title = l.Title,
                    DurationInMinutes = l.DurationInMinutes,
                    IsFreePreview = l.IsFreePreview,
                    Order = l.Order,
                    VideoUrl = null // Masked for public endpoint; served via Feature 5 enrollment check
                })
                .ToList();

            var detailDto = new CourseDetailDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                ImageUrl = course.ImageUrl,
                Rating = course.Rating,
                InstructorName = course.InstructorName,
                LessonCount = course.Lessons.Count,
                CreatedAt = course.CreatedAt,
                Lessons = lessonDtos.AsReadOnly()
            };

            return Result<CourseDetailDto>.Success(AppMessageCodes.COURSE_RETRIEVED, detailDto);
        }
    }
}
