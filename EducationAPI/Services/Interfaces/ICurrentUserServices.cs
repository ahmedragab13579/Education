using Application.Auth.Dtos.Response;
using Domain.Results;
using System;

namespace Application.Services.Interfaces
{
    public interface ICurrentUserServices
    {
        Guid UserId { get; }
        string Role { get; }
        bool IsAuthenticated { get; }

        Result<GetMeResponseDto> GetMe();
    }
}
