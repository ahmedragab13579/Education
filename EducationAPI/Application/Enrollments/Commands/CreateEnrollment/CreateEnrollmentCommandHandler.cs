using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Enrollments.Commands.CreateEnrollment
{
    public class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, Result<bool>>
    {
        private readonly AppDbContext _context;

        public CreateEnrollmentCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
        {
            var existingCourseIds = await _context.Set<Enrollment>()
                .Where(e => e.UserId == request.UserId && request.CourseIds.Contains(e.CourseId) && e.IsActive)
                .Select(e => e.CourseId)
                .ToListAsync(cancellationToken);

            var newCourseIds = request.CourseIds.Except(existingCourseIds).Distinct().ToList();

            if (newCourseIds.Count == 0)
            {
                return Result<bool>.Success(AppMessageCodes.ENROLLMENT_CREATED, true);
            }

            foreach (var courseId in newCourseIds)
            {
                var enrollment = new Enrollment(request.UserId, courseId);
                _context.Set<Enrollment>().Add(enrollment);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(AppMessageCodes.ENROLLMENT_CREATED, true);
        }
    }
}
