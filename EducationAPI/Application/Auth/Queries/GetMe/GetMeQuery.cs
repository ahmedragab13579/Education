using Application.Auth.Dtos.Response;
using Domain.Results;
using MediatR;
using System;

namespace Application.Auth.Queries.GetMe
{
    public record GetMeQuery(Guid? UserId = null) : IRequest<Result<GetMeResponseDto>>;
}
