using System.Net;
using System.Net.Http.Json;
using Application.Cart.Dtos.Requests;
using Application.Orders.Dtos.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class OrdersIntegrationTests : BaseIntegrationTest
{
    public OrdersIntegrationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Checkout_WithActiveCart_CreatesCompletedOrderAndClearsCart()
    {
        // Arrange - Seed User, Course, and Cart
        await AuthenticateAsStudentAsync();

        var course = new Course("Docker & Kubernetes for Developers", "Master containerization", 79.99m, "Cloud Specialist");
        DbContext.Set<Course>().Add(course);
        await DbContext.SaveChangesAsync();

        // Add course to cart via endpoint
        var addCartResponse = await HttpClient.PostAsJsonAsync("/api/cart/items", new AddItemToCartRequest(course.Id));
        addCartResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - Execute Checkout
        var checkoutResponse = await HttpClient.PostAsync("/api/checkout", null);

        // Assert 1: HTTP Response
        checkoutResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await checkoutResponse.Content.ReadFromJsonAsync<Result<OrderDetailDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Status.Should().Be("Completed");
        result.Data.TotalAmount.Should().Be(79.99m);
        result.Data.Items.Should().HaveCount(1);
        result.Data.Items.First().PurchasePrice.Should().Be(79.99m);

        // Assert 2: Database Order status and snapshot price
        var orderInDb = await DbContext.Set<Order>()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == result.Data.Id);

        orderInDb.Should().NotBeNull();
        orderInDb!.Status.Should().Be(OrderStatus.Completed);
        orderInDb.Items.Should().HaveCount(1);
        orderInDb.Items.First().PurchasePrice.Should().Be(79.99m);
        orderInDb.Items.First().CourseId.Should().Be(course.Id);

        // Assert 3: Database Cart is empty
        var cartInDb = await DbContext.Set<Cart>()
            .Include(c => c.Items)
            .FirstOrDefaultAsync();

        cartInDb.Should().NotBeNull();
        cartInDb!.Items.Should().BeEmpty();
    }
}
