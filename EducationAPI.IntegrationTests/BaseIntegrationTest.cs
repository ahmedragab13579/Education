using System.Data.Common;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Auth.Commands.Login;
using Application.Auth.Dtos.Responses;
using Domain.Entities;
using Domain.Results;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace EducationAPI.IntegrationTests;

public abstract class BaseIntegrationTest : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly IServiceScope _scope;
    private Respawner? _respawner;
    private DbConnection _dbConnection = default!;

    protected CustomWebApplicationFactory Factory { get; }
    protected HttpClient HttpClient { get; }
    protected AppDbContext DbContext { get; }

    protected BaseIntegrationTest(CustomWebApplicationFactory factory)
    {
        Factory = factory;
        HttpClient = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        DbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
    }

    public async Task InitializeAsync()
    {
        await DbContext.Database.MigrateAsync();

        _dbConnection = DbContext.Database.GetDbConnection();
        await _dbConnection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = [new Respawn.Graph.Table("__EFMigrationsHistory")]
        });
    }

    protected async Task<string> AuthenticateAsAdminAsync(string? email = null, string password = "Password123!")
    {
        email ??= $"admin_{Guid.NewGuid():N}@example.com";

        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new ApplicationRole("Admin"));
            }

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser("Admin", "User", email, email);
                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create admin user '{email}': {errors}");
                }
                await userManager.AddToRoleAsync(user, "Admin");
            }
        }

        var loginResponse = await HttpClient.PostAsJsonAsync("/api/auth/login", new LoginCommand(email, password));
        var result = await loginResponse.Content.ReadFromJsonAsync<Result<AuthResponse>>();

        if (result == null || !result.IsSuccess || result.Data == null)
        {
            throw new InvalidOperationException($"Failed to authenticate admin '{email}'. Status: {loginResponse.StatusCode}, Code: {result?.Code}");
        }

        var token = result.Data.AccessToken;
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return token;
    }

    protected async Task<string> AuthenticateAsStudentAsync(string? email = null, string password = "Password123!")
    {
        email ??= $"student_{Guid.NewGuid():N}@example.com";

        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            if (!await roleManager.RoleExistsAsync("Student"))
            {
                await roleManager.CreateAsync(new ApplicationRole("Student"));
            }

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser("Student", "User", email, email);
                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create student user '{email}': {errors}");
                }
                await userManager.AddToRoleAsync(user, "Student");
            }
        }

        var loginResponse = await HttpClient.PostAsJsonAsync("/api/auth/login", new LoginCommand(email, password));
        var result = await loginResponse.Content.ReadFromJsonAsync<Result<AuthResponse>>();

        if (result == null || !result.IsSuccess || result.Data == null)
        {
            throw new InvalidOperationException($"Failed to authenticate student '{email}'. Status: {loginResponse.StatusCode}, Code: {result?.Code}");
        }

        var token = result.Data.AccessToken;
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return token;
    }

    public async Task DisposeAsync()
    {
        if (_respawner != null && _dbConnection != null)
        {
            await _respawner.ResetAsync(_dbConnection);
            await _dbConnection.CloseAsync();
        }
        _scope.Dispose();
    }
}
