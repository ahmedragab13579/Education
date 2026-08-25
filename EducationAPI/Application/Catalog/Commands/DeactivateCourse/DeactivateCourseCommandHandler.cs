using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Commands.DeactivateCourse
{
    public class DeactivateCourseCommandHandler : IRequestHandler<DeactivateCourseCommand, Result<bool>>
    {
        private readonly AppDbContext _context;

        public DeactivateCourseCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeactivateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Set<Course>()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (course == null)
            {
                return Result<bool>.Fail(AppMessageCodes.COURSE_NOT_FOUND, ErrorType.NotFound);
            }

            course.Deactivate();
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(AppMessageCodes.COURSE_DEACTIVATED, true);
        }
    }
}
