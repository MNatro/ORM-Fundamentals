using Microsoft.EntityFrameworkCore;
using ORM.Common.Enums;
using ORM.Common.Models;
using ORM.EntityFramework.Data;
using ORM.EntityFramework.Repositories;
using Xunit;

namespace ORM.Tests.EntityFramework;

public class ProductRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new ProductRepository(_context);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct_WhenValidProductProvided()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };

        // Act
        var result = await _repository.CreateAsync(product);

        // Assert
        Assert.NotEqual(0, result.Id);
        Assert.Equal("Test Product", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        await _repository.CreateAsync(product);

        // Act
        var result = await _repository.GetByIdAsync(product.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Test Product", result.Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var product1 = new Product { Name = "Product 1", Weight = 1, Height = 1, Width = 1, Length = 1 };
        var product2 = new Product { Name = "Product 2", Weight = 2, Height = 2, Width = 2, Length = 2 };
        
        await _repository.CreateAsync(product1);
        await _repository.CreateAsync(product2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct_WhenValidProductProvided()
    {
        // Arrange
        var product = new Product
        {
            Name = "Original Name",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        await _repository.CreateAsync(product);

        // Act
        product.Name = "Updated Name";
        var result = await _repository.UpdateAsync(product);

        // Assert
        Assert.Equal("Updated Name", result.Name);
        
        var updatedProduct = await _repository.GetByIdAsync(product.Id);
        Assert.Equal("Updated Name", updatedProduct?.Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        await _repository.CreateAsync(product);

        // Act
        var result = await _repository.DeleteAsync(product.Id);

        // Assert
        Assert.True(result);
        
        var deletedProduct = await _repository.GetByIdAsync(product.Id);
        Assert.Null(deletedProduct);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Act
        var result = await _repository.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
