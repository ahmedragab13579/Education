using System;

namespace Application.Services.Interfaces
{
    public interface ICookieService
    {
        void SetTokenCookie(string accessToken, string refreshToken);
        void ClearTokenCookies();
        string GetRefreshToken();
    }
}
