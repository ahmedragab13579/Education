using Application.Auth.Dtos.Response;
using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;

namespace Infrastructure.Services.Implementation
{
    public class CurrentUserService : ICurrentUserServices
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public Guid UserId
        {
            get
            {
                var id = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                         ?? User?.FindFirst("UserId")?.Value;
                return Guid.TryParse(id, out var parsedId) ? parsedId : Guid.Empty;
            }
        }

        public string Role => User?.FindFirst(ClaimTypes.Role)?.Value 
                              ?? User?.FindFirst("Role")?.Value 
                              ?? string.Empty;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public Result<GetMeResponseDto> GetMe()
        {
            if (!IsAuthenticated || UserId == Guid.Empty)
            {
                return Result<GetMeResponseDto>.Fail(AppMessageCodes.INVALID_TOKEN, ErrorType.Unauthorized);
            }

            var email = User?.FindFirst(ClaimTypes.Email)?.Value ?? User?.FindFirst("Email")?.Value ?? string.Empty;
            var firstName = User?.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty;
            var lastName = User?.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty;

            var result = new GetMeResponseDto
            {
                UserId = UserId,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = Role,
                IsAuthenticated = IsAuthenticated
            };

            return Result<GetMeResponseDto>.Success(AppMessageCodes.ME_SUCCESS, result);
        }
    }
}
