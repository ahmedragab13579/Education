using Domain.Results;
using MediatR;
using System;

namespace Application.Auth.Commands.ChangePassword
{
    public record ChangePasswordCommand(
        Guid UserId,
        string CurrentPassword,
        string NewPassword,
        string ConfirmNewPassword
    ) : IRequest<Result<bool>>;
}
