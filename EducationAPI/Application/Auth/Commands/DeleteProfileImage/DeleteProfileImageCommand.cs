using Domain.Results;
using MediatR;

namespace Application.Auth.Commands.DeleteProfileImage
{
    public record DeleteProfileImageCommand : IRequest<Result<bool>>;
}
