using MediatR;
using System;
using System.Collections.Generic;

namespace Domain.Events
{
    public record OrderCompletedEvent(
        Guid OrderId,
        Guid UserId,
        IReadOnlyCollection<Guid> CourseIds
    ) : INotification;
}
