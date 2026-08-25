using Domain.Results;
using MediatR;
using System;
using System.Collections.Generic;

namespace Application.Enrollments.Commands.CreateEnrollment
{
    public record CreateEnrollmentCommand(Guid UserId, IReadOnlyCollection<Guid> CourseIds) : IRequest<Result<bool>>;
}
