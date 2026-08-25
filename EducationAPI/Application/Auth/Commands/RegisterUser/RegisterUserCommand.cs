using Application.Auth.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.RegisterUser
{
    public record RegisterUserCommand(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string ConfirmPassword
    ) : IRequest<Result<AuthResponse>>;
}
