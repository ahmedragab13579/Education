using Application.Enrollments.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Enrollments.Queries.GetMyCourses
{
    public class GetMyCoursesQueryHandler : IRequestHandler<GetMyCoursesQuery, Result<IReadOnlyCollection<MyCourseDto>>>
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserServices _currentUser;

        public GetMyCoursesQueryHandler(AppDbContext context, ICurrentUserServices currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<IReadOnlyCollection<MyCourseDto>>> Handle(GetMyCoursesQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var enrollments = await _context.Set<Enrollment>()
                .AsNoTracking()
                .Where(e => e.UserId == userId && e.IsActive)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync(cancellationToken);

            if (enrollments.Count == 0)
            {
                return Result<IReadOnlyCollection<MyCourseDto>>.Success(
                    AppMessageCodes.MY_COURSES_RETRIEVED,
                    Array.Empty<MyCourseDto>());
            }

            var courseIds = enrollments.Select(e => e.CourseId).ToList();
            var courses = await _context.Set<Course>()
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Title, c.ImageUrl })
                .ToListAsync(cancellationToken);

            var myCourses = enrollments.Select(e =>
            {
                var course = courses.FirstOrDefault(c => c.Id == e.CourseId);
                return new MyCourseDto
                {
                    CourseId = e.CourseId,
                    CourseTitle = course?.Title ?? "Enrolled Course",
                    CourseImageUrl = course?.ImageUrl ?? string.Empty,
                    EnrollmentDate = e.EnrollmentDate
                };
            }).ToList();

            return Result<IReadOnlyCollection<MyCourseDto>>.Success(AppMessageCodes.MY_COURSES_RETRIEVED, myCourses.AsReadOnly());
        }
    }
}
