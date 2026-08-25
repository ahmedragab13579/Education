using Application.Auth.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.Login
{
    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<Result<AuthResponse>>;
}
