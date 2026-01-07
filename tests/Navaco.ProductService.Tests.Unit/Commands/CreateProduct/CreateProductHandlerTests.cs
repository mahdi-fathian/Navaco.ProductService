using FluentAssertions;
using Moq;
using Navaco.ProductService.Application.Commands.CreateProduct;
using Navaco.ProductService.Domain.Entities;
using Navaco.ProductService.Domain.Interfaces;
using Navaco.ProductService.Domain.ValueObjects;
using Xunit;

namespace Navaco.ProductService.Tests.Unit.Commands.CreateProduct;

public class CreateProductHandlerTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateProductHandler(_productRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenValidCommand()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Description = "A test product",
            Price = new Money(100.00m, "USD"),
            Category = "Electronics"
        };

        Product createdProduct = null;
        _productRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => createdProduct = p)
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        createdProduct.Should().NotBeNull();
        createdProduct.Name.Should().Be("Test Product");
        createdProduct.Description.Should().Be("A test product");
        createdProduct.Price.Should().Be(new Money(100.00m, "USD"));
        createdProduct.Category.Should().Be("Electronics");
        _productRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}