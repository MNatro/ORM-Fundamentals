using ORM.Common.Enums;
using ORM.Common.Models;
using ORM.Dapper.Repositories;
using Xunit;

namespace ORM.Tests.Dapper;

public class ProductRepositoryTests
{
    private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ORMFundamentalsTest;Integrated Security=True;";
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        _repository = new ProductRepository(_connectionString);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct_WhenValidProductProvided()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product Dapper",
            Description = "Test Description Dapper",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };

        // Act
        var result = await _repository.CreateAsync(product);

        // Assert
        Assert.NotEqual(0, result.Id);
        Assert.Equal("Test Product Dapper", result.Name);

        // Cleanup
        await _repository.DeleteAsync(result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product Get",
            Description = "Test Description Get",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        var createdProduct = await _repository.CreateAsync(product);

        try
        {
            // Act
            var result = await _repository.GetByIdAsync(createdProduct.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createdProduct.Id, result.Id);
            Assert.Equal("Test Product Get", result.Name);
        }
        finally
        {
            // Cleanup
            await _repository.DeleteAsync(createdProduct.Id);
        }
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
        var createdProduct = await _repository.CreateAsync(product);

        try
        {
            // Act
            createdProduct.Name = "Updated Name";
            var result = await _repository.UpdateAsync(createdProduct);

            // Assert
            Assert.Equal("Updated Name", result.Name);
            
            var updatedProduct = await _repository.GetByIdAsync(createdProduct.Id);
            Assert.Equal("Updated Name", updatedProduct?.Name);
        }
        finally
        {
            // Cleanup
            await _repository.DeleteAsync(createdProduct.Id);
        }
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product Delete",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        var createdProduct = await _repository.CreateAsync(product);

        // Act
        var result = await _repository.DeleteAsync(createdProduct.Id);

        // Assert
        Assert.True(result);
        
        var deletedProduct = await _repository.GetByIdAsync(createdProduct.Id);
        Assert.Null(deletedProduct);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Act
        var result = await _repository.DeleteAsync(999999);

        // Assert
        Assert.False(result);
    }
}
