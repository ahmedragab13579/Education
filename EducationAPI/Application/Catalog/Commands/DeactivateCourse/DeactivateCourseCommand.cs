using Domain.Results;
using MediatR;
using System;

namespace Application.Catalog.Commands.DeactivateCourse
{
    public record DeactivateCourseCommand(
        Guid Id
    ) : IRequest<Result<bool>>;
}
