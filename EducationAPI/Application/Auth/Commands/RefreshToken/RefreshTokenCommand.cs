using Application.Auth.Dtos.Responses;
using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.RefreshToken
{
    public record RefreshTokenCommand(
        string AccessToken,
        string RefreshToken
    ) : IRequest<Result<AuthResponse>>;
}
