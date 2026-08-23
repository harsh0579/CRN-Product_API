using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Application.Services;
using CRN.ProductApi.Domain.Entities;
using CRN.ProductApi.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace CRN.ProductApi.Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IItemRepository> _itemRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ProductService _sut; // "system under test"

    public ProductServiceTests()
    {
        _unitOfWork.Setup(u => u.Products).Returns(_productRepository.Object);
        _unitOfWork.Setup(u => u.Items).Returns(_itemRepository.Object);

        _sut = new ProductService(_unitOfWork.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedProduct_WhenItExists()
    {
        // Arrange
        var product = new Product { Id = 1, ProductName = "Keyboard", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        _productRepository.Setup(r => r.GetByIdWithItemsAsync(1)).ReturnsAsync(product);

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert
        result.Id.Should().Be(1);
        result.ProductName.Should().Be("Keyboard");
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenProductDoesNotExist()
    {
        _productRepository.Setup(r => r.GetByIdWithItemsAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        var act = async () => await _sut.GetByIdAsync(999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_SetsAuditFields_AndPersistsProduct()
    {
        var dto = new CreateProductDto { ProductName = "Monitor" };

        Product? savedProduct = null;
        _productRepository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => savedProduct = p)
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(dto, "jane.doe");

        savedProduct.Should().NotBeNull();
        savedProduct!.ProductName.Should().Be("Monitor");
        savedProduct.CreatedBy.Should().Be("jane.doe");
        result.ProductName.Should().Be("Monitor");
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenProductDoesNotExist()
    {
        _productRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        var act = async () => await _sut.DeleteAsync(42);

        await act.Should().ThrowAsync<NotFoundException>();
        _productRepository.Verify(r => r.Remove(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesProduct_WhenItExists()
    {
        var product = new Product { Id = 5, ProductName = "Mouse" };
        _productRepository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(product);

        await _sut.DeleteAsync(5);

        _productRepository.Verify(r => r.Remove(product), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
