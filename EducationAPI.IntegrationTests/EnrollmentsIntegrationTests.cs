using System.Net;
using System.Net.Http.Json;
using Application.Cart.Dtos.Requests;
using Application.Enrollments.Dtos.Responses;
using Domain.Entities;
using Domain.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class EnrollmentsIntegrationTests : BaseIntegrationTest
{
    public EnrollmentsIntegrationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task EventDrivenEnrollment_AfterSuccessfulCheckout_CreatesEnrollmentRecordInDatabase()
    {
        // Arrange
        await AuthenticateAsStudentAsync("enrollment.student@example.com");

        var course = new Course("Docker Mastery", "Complete Docker guide", 49.99m, "DevOps Expert");
        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        await HttpClient.PostAsJsonAsync("/api/cart/items", new AddItemToCartRequest(course.Id));

        // Act - Process checkout
        var checkoutResponse = await HttpClient.PostAsync("/api/checkout", null);
        checkoutResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Assert - Enrollment entity created via event handler
        var userInDb = await DbContext.Users.FirstAsync(u => u.Email == "enrollment.student@example.com");
        var enrollmentInDb = await DbContext.Set<Enrollment>()
            .FirstOrDefaultAsync(e => e.UserId == userInDb.Id && e.CourseId == course.Id);

        enrollmentInDb.Should().NotBeNull();
        enrollmentInDb!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetLessonContent_EnrolledUser_ReturnsOkAndVideoUrl()
    {
        // Arrange - User purchases course with a lesson
        await AuthenticateAsStudentAsync("enrolled.user@example.com");

        var course = new Course("Clean Code Principles", "Learn clean code in C#", 39.99m, "Robert Coder");
        var lesson = new Lesson(course.Id, "Lesson 1: Naming Conventions", 15, "https://video.cloudinary.com/lesson1.mp4", false, 1);
        course.AddLesson(lesson);

        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        await HttpClient.PostAsJsonAsync("/api/cart/items", new AddItemToCartRequest(course.Id));
        await HttpClient.PostAsync("/api/checkout", null);

        // Act - Request lesson video content
        var response = await HttpClient.GetAsync($"/api/enrollments/courses/{course.Id}/lessons/{lesson.Id}/play");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<GetLessonContentDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.VideoUrl.Should().Be("https://video.cloudinary.com/lesson1.mp4");
        result.Data.LessonId.Should().Be(lesson.Id);
    }

    [Fact]
    public async Task GetLessonContent_NotEnrolledUser_ReturnsForbidden()
    {
        // Arrange - User is authenticated but NOT enrolled in the course
        await AuthenticateAsStudentAsync("unregistered.user@example.com");

        var course = new Course("Advanced System Design", "High scale architecture", 99.99m, "System Architect");
        var lesson = new Lesson(course.Id, "Lesson 1: Microservices", 30, "https://video.cloudinary.com/secret.mp4", false, 1);
        course.AddLesson(lesson);

        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        // Act - Attempt to access lesson content without buying course
        var response = await HttpClient.GetAsync($"/api/enrollments/courses/{course.Id}/lessons/{lesson.Id}/play");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
