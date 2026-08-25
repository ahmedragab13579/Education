using System.Net;
using System.Net.Http.Json;
using Application.Cart.Dtos.Requests;
using Application.Cart.Dtos.Responses;
using Domain.Entities;
using Domain.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class CartIntegrationTests : BaseIntegrationTest
{
    public CartIntegrationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task AddItemToCart_Success_IncreasesItemCountAndCalculatesTotalPrice()
    {
        // Arrange
        await AuthenticateAsStudentAsync();

        var course = new Course("C# Design Patterns", "Master GoF patterns", 29.99m, "John Architect");
        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        var request = new AddItemToCartRequest(course.Id);

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/cart/items", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<CartDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Items.Should().HaveCount(1);
        result.Data.TotalPrice.Should().Be(29.99m);

        var cartInDb = await DbContext.Set<Cart>()
            .Include(c => c.Items)
            .FirstOrDefaultAsync();
        cartInDb.Should().NotBeNull();
        cartInDb!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddItemToCart_DuplicateCourse_ReturnsError()
    {
        // Arrange
        await AuthenticateAsStudentAsync();

        var course = new Course("C# Basics", "Learn basic C#", 19.99m, "John Coder");
        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        var request = new AddItemToCartRequest(course.Id);

        // Add item first time
        var firstResponse = await HttpClient.PostAsJsonAsync("/api/cart/items", request);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - Add item second time
        var duplicateResponse = await HttpClient.PostAsJsonAsync("/api/cart/items", request);

        // Assert - Conflict or BadRequest
        duplicateResponse.IsSuccessStatusCode.Should().BeFalse();

        var result = await duplicateResponse.Content.ReadFromJsonAsync<Result<CartDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ClearCart_Success_RemovesAllItemsFromDatabase()
    {
        // Arrange
        await AuthenticateAsStudentAsync();

        var course1 = new Course("Course A", "Desc A", 10.00m, "Inst A");
        var course2 = new Course("Course B", "Desc B", 20.00m, "Inst B");
        DbContext.Set<Course>().AddRange(course1, course2);
        await DbContext.SaveChangesAsync();

        await HttpClient.PostAsJsonAsync("/api/cart/items", new AddItemToCartRequest(course1.Id));
        await HttpClient.PostAsJsonAsync("/api/cart/items", new AddItemToCartRequest(course2.Id));

        // Act
        var response = await HttpClient.DeleteAsync("/api/cart");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var cartInDb = await DbContext.Set<Cart>()
            .Include(c => c.Items)
            .FirstOrDefaultAsync();
        cartInDb.Should().NotBeNull();
        cartInDb!.Items.Should().BeEmpty();
    }
}
