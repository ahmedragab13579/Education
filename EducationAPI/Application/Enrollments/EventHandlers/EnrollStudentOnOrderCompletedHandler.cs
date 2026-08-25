using Application.Enrollments.Commands.CreateEnrollment;
using Domain.Events;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Enrollments.EventHandlers
{
    public class EnrollStudentOnOrderCompletedHandler : INotificationHandler<OrderCompletedEvent>
    {
        private readonly ISender _mediator;

        public EnrollStudentOnOrderCompletedHandler(ISender mediator)
        {
            _mediator = mediator;
        }

        public async Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
        {
            if (notification.CourseIds == null || notification.CourseIds.Count == 0)
                return;

            var command = new CreateEnrollmentCommand(notification.UserId, notification.CourseIds);
            await _mediator.Send(command, cancellationToken);
        }
    }
}
