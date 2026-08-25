using System.Net;
using System.Net.Http.Json;
using Application.Auth.Commands.Login;
using Application.Auth.Commands.RegisterUser;
using Application.Auth.Dtos.Responses;
using Domain.Entities;
using Domain.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class IdentityIntegrationTests : BaseIntegrationTest
{
    public IdentityIntegrationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Register_ValidUser_ReturnsOkAndCreatesUserInDatabase()
    {
        // Arrange
        var command = new RegisterUserCommand(
            FirstName: "John",
            LastName: "Doe",
            Email: "john.doe@example.com",
            Password: "Password123!",
            ConfirmPassword: "Password123!"
        );

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/auth/register", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.AccessToken.Should().NotBeNullOrEmpty();
        result.Data.RefreshToken.Should().NotBeNullOrEmpty();

        var userInDb = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == "john.doe@example.com");
        userInDb.Should().NotBeNull();
        userInDb!.FirstName.Should().Be("John");
        userInDb.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var command = new RegisterUserCommand(
            FirstName: "Jane",
            LastName: "Doe",
            Email: "duplicate@example.com",
            Password: "Password123!",
            ConfirmPassword: "Password123!"
        );

        // Register first time
        var firstResponse = await HttpClient.PostAsJsonAsync("/api/auth/register", command);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - Register second time with same email
        var duplicateResponse = await HttpClient.PostAsJsonAsync("/api/auth/register", command);

        // Assert
        duplicateResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var result = await duplicateResponse.Content.ReadFromJsonAsync<Result<AuthResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task Login_RegisteredUser_ReturnsAccessTokenAndRefreshToken()
    {
        // Arrange - Register user first
        var registerCommand = new RegisterUserCommand(
            FirstName: "Alice",
            LastName: "Smith",
            Email: "alice.smith@example.com",
            Password: "Password123!",
            ConfirmPassword: "Password123!"
        );
        await HttpClient.PostAsJsonAsync("/api/auth/register", registerCommand);

        var loginCommand = new LoginCommand(
            Email: "alice.smith@example.com",
            Password: "Password123!"
        );

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/auth/login", loginCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.AccessToken.Should().NotBeNullOrEmpty();
        result.Data.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/cart");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
