using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.ResetPassword
{
    public record ResetPasswordCommand(
        string Email,
        string Token,
        string NewPassword,
        string ConfirmNewPassword
    ) : IRequest<Result<bool>>;
}
