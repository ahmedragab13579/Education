using Application.Enrollments.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Enrollments.Queries.GetLessonContent
{
    public class GetLessonContentQueryHandler : IRequestHandler<GetLessonContentQuery, Result<GetLessonContentDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public GetLessonContentQueryHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<GetLessonContentDto>> Handle(GetLessonContentQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            // Hard enrollment guard: fast lookup to verify active enrollment
            var isEnrolled = await _context.Set<Enrollment>()
                .AsNoTracking()
                .AnyAsync(e => e.UserId == userId && e.CourseId == request.CourseId && e.IsActive, cancellationToken);

            if (!isEnrolled)
            {
                return Result<GetLessonContentDto>.Fail(AppMessageCodes.LESSON_ACCESS_DENIED, ErrorType.Forbidden);
            }

            var lesson = await _context.Set<Lesson>()
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == request.LessonId && l.CourseId == request.CourseId, cancellationToken);

            if (lesson == null)
            {
                return Result<GetLessonContentDto>.Fail(AppMessageCodes.LESSON_NOT_FOUND_OR_INACCESSIBLE, ErrorType.NotFound);
            }

            var dto = new GetLessonContentDto
            {
                LessonId = lesson.Id,
                Title = lesson.Title,
                VideoUrl = lesson.VideoUrl,
                DurationInMinutes = lesson.DurationInMinutes
            };

            return Result<GetLessonContentDto>.Success(AppMessageCodes.LESSON_CONTENT_RETRIEVED, dto);
        }
    }
}
