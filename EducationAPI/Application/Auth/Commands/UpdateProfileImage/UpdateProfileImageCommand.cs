using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Auth.Commands.UpdateProfileImage
{
    public record UpdateProfileImageCommand(IFormFile File) : IRequest<Result<string>>;
}
