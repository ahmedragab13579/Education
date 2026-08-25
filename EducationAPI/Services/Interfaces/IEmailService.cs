
namespace Application.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string email, string token, CancellationToken ct);
    }
}
