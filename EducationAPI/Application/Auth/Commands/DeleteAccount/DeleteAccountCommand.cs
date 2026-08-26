using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.DeleteAccount
{
    public record DeleteAccountCommand(string Password) : IRequest<Result<bool>>;
}
