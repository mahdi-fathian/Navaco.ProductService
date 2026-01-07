using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Navaco.ProductService.Api;
using Navaco.ProductService.Domain.Entities;
using Navaco.ProductService.Domain.ValueObjects;
using Navaco.ProductService.Infrastructure.Persistence;
using System.Net.Http.Json;
using Xunit;

namespace Navaco.ProductService.Tests.Integration;

public class ProductControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ProductControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace DbContext with in-memory SQLite for testing
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ProductDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ProductDbContext>(options =>
                {
                    options.UseSqlite("DataSource=:memory:");
                });

                // Ensure database is created
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
                db.Database.EnsureCreated();
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnCreated_WhenValidRequest()
    {
        // Arrange
        var request = new
        {
            Name = "Test Product",
            Description = "A test product",
            Price = new { Amount = 100.00m, Currency = "USD" },
            Category = "Electronics"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/products", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var createdProduct = await response.Content.ReadFromJsonAsync<Product>();
        createdProduct.Should().NotBeNull();
        createdProduct.Name.Should().Be("Test Product");
        createdProduct.Description.Should().Be("A test product");
        createdProduct.Price.Amount.Should().Be(100.00m);
        createdProduct.Price.Currency.Should().Be("USD");
        createdProduct.Category.Should().Be("Electronics");
        createdProduct.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetProductById_ShouldReturnProduct_WhenExists()
    {
        // Arrange
        var createRequest = new
        {
            Name = "Existing Product",
            Description = "An existing product",
            Price = new { Amount = 50.00m, Currency = "EUR" },
            Category = "Books"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/products", createRequest);
        var createdProduct = await createResponse.Content.ReadFromJsonAsync<Product>();
        var productId = createdProduct.Id;

        // Act
        var response = await _client.GetAsync($"/api/v1/products/{productId}");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        var product = await response.Content.ReadFromJsonAsync<Product>();
        product.Should().NotBeNull();
        product.Id.Should().Be(productId);
        product.Name.Should().Be("Existing Product");
    }

    [Fact]
    public async Task GetProductById_ShouldReturnNotFound_WhenNotExists()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/products/00000000-0000-0000-0000-000000000000");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }
}