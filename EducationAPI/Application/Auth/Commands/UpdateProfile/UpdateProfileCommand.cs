using Application.Auth.Dtos.Response;
using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.UpdateProfile
{
    public record UpdateProfileCommand(
        string FirstName,
        string LastName,
        string UserName
    ) : IRequest<Result<GetMeResponseDto>>;
}
