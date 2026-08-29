using Application.Catalog.Dtos.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Commands.AddLessonToCourse
{
    public class AddLessonToCourseCommandHandler : IRequestHandler<AddLessonToCourseCommand, Result<LessonDto>>
    {
        private readonly AppDbContext _context;

        public AddLessonToCourseCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<LessonDto>> Handle(AddLessonToCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Set<Course>()
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);

            if (course == null)
            {
                return Result<LessonDto>.Fail(AppMessageCodes.COURSE_NOT_FOUND, ErrorType.NotFound);
            }

            var lesson = new Lesson(
                course.Id,
                request.Title,
                request.DurationInMinutes,
                request.VideoUrl,
                request.IsFreePreview,
                request.Order,
                request.Link
            );

            course.AddLesson(lesson);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                DurationInMinutes = lesson.DurationInMinutes,
                IsFreePreview = lesson.IsFreePreview,
                Order = lesson.Order,
                VideoUrl = lesson.VideoUrl,
                Link = lesson.Link
            };

            return Result<LessonDto>.Success(AppMessageCodes.LESSON_ADDED, dto);
        }
    }
}
