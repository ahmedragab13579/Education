namespace Application.Auth.Dtos.Requests
{
    public record UpdateProfileRequest(
        string FirstName,
        string LastName,
        string UserName
    );
}
