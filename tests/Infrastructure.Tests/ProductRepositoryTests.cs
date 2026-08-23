using CRN.ProductApi.Domain.Entities;
using CRN.ProductApi.Infrastructure.Data;
using CRN.ProductApi.Infrastructure.Data.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CRN.ProductApi.Infrastructure.Tests;

public class ProductRepositoryTests
{
    /// <summary>
    /// Each test gets its own uniquely-named in-memory database so tests never
    /// interfere with one another, without needing a real SQL Server instance.
    /// </summary>
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddAsync_Then_GetByIdAsync_ReturnsSavedProduct()
    {
        await using var context = CreateContext();
        var repository = new ProductRepository(context);

        var product = new Product { ProductName = "Webcam", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        await repository.AddAsync(product);
        await context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(product.Id);

        found.Should().NotBeNull();
        found!.ProductName.Should().Be("Webcam");
    }

    [Fact]
    public async Task GetByIdWithItemsAsync_IncludesRelatedItems()
    {
        await using var context = CreateContext();
        var repository = new ProductRepository(context);

        var product = new Product { ProductName = "Laptop", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        product.Items.Add(new Item { Quantity = 5 });
        product.Items.Add(new Item { Quantity = 2 });

        await repository.AddAsync(product);
        await context.SaveChangesAsync();

        var found = await repository.GetByIdWithItemsAsync(product.Id);

        found.Should().NotBeNull();
        found!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsCorrectPageAndTotalCount()
    {
        await using var context = CreateContext();
        var repository = new ProductRepository(context);

        for (var i = 1; i <= 15; i++)
        {
            await repository.AddAsync(new Product { ProductName = $"Product {i}", CreatedBy = "admin", CreatedOn = DateTime.UtcNow });
        }
        await context.SaveChangesAsync();

        var (items, totalCount) = await repository.GetPagedAsync(page: 2, pageSize: 10);

        totalCount.Should().Be(15);
        items.Should().HaveCount(5); // second page of a 15-item set with page size 10
    }

    [Fact]
    public async Task Remove_DeletesProduct()
    {
        await using var context = CreateContext();
        var repository = new ProductRepository(context);

        var product = new Product { ProductName = "Old Item", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        await repository.AddAsync(product);
        await context.SaveChangesAsync();

        repository.Remove(product);
        await context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(product.Id);
        found.Should().BeNull();
    }
}
