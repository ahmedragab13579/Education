using System.Net;
using System.Net.Http.Json;
using Application.Catalog.Dtos.Responses;
using Domain.Entities;
using Domain.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class CatalogIntegrationTests : BaseIntegrationTest
{
    public CatalogIntegrationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task CreateCourse_AsAdmin_ReturnsOkAndSavesCourseInDatabase()
    {
        // Arrange
        await AuthenticateAsAdminAsync();

        using var formData = new MultipartFormDataContent();
        formData.Add(new StringContent("Mastering ASP.NET Core"), "Title");
        formData.Add(new StringContent("Learn clean architecture and integration testing"), "Description");
        formData.Add(new StringContent("49.99"), "Price");
        formData.Add(new StringContent("John Admin"), "InstructorName");

        // Act
        var response = await HttpClient.PostAsync("/api/courses", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var courseInDb = await DbContext.Set<Course>()
            .FirstOrDefaultAsync(c => c.Title == "Mastering ASP.NET Core");
        courseInDb.Should().NotBeNull();
        courseInDb!.Price.Should().Be(49.99m);
        courseInDb.InstructorName.Should().Be("John Admin");
    }

    [Fact]
    public async Task CreateCourse_AsStudent_ReturnsForbidden()
    {
        // Arrange
        await AuthenticateAsStudentAsync();

        using var formData = new MultipartFormDataContent();
        formData.Add(new StringContent("Unauthorized Course"), "Title");
        formData.Add(new StringContent("Should not be allowed"), "Description");
        formData.Add(new StringContent("19.99"), "Price");
        formData.Add(new StringContent("Student User"), "InstructorName");

        // Act
        var response = await HttpClient.PostAsync("/api/courses", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RetrieveCatalog_WithSeededCourses_ReturnsAllCourses()
    {
        // Arrange - Seed 3 courses
        var course1 = new Course("Course 1", "Desc 1", 10.00m, "Instructor 1");
        var course2 = new Course("Course 2", "Desc 2", 20.00m, "Instructor 2");
        var course3 = new Course("Course 3", "Desc 3", 30.00m, "Instructor 3");

        DbContext.Set<Course>().AddRange(course1, course2, course3);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await HttpClient.GetAsync("/api/courses");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<PagedResult<CourseDto>>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Items.Should().HaveCount(3);
        result.Data.TotalCount.Should().Be(3);
    }
}
