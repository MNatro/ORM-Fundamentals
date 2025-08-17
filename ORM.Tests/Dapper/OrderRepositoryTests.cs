using ORM.Common.DTOs;
using ORM.Common.Enums;
using ORM.Common.Models;
using ORM.Dapper.Repositories;
using Xunit;

namespace ORM.Tests.Dapper;

public class OrderRepositoryTests
{
    private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ORMFundamentalsTest;Integrated Security=True;";
    private readonly OrderRepository _orderRepository;
    private readonly ProductRepository _productRepository;

    public OrderRepositoryTests()
    {
        _orderRepository = new OrderRepository(_connectionString);
        _productRepository = new ProductRepository(_connectionString);
    }

    private async Task<Product> CreateTestProduct()
    {
        var product = new Product
        {
            Name = "Test Product Dapper Order",
            Description = "Test Description Dapper Order",
            Weight = 10.5m,
            Height = 20.0m,
            Width = 15.0m,
            Length = 25.0m
        };
        return await _productRepository.CreateAsync(product);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateOrder_WhenValidOrderProvided()
    {
        // Arrange
        var product = await CreateTestProduct();
        var order = new Order
        {
            Status = OrderStatus.NotStarted,
            ProductId = product.Id
        };

        try
        {
            // Act
            var result = await _orderRepository.CreateAsync(order);

            // Assert
            Assert.NotEqual(0, result.Id);
            Assert.Equal(OrderStatus.NotStarted, result.Status);
            Assert.Equal(product.Id, result.ProductId);
            Assert.True(result.CreatedDate > DateTime.MinValue);
            Assert.True(result.UpdatedDate > DateTime.MinValue);

            // Cleanup
            await _orderRepository.DeleteAsync(result.Id);
        }
        finally
        {
            await _productRepository.DeleteAsync(product.Id);
        }
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnOrder_WhenOrderExists()
    {
        // Arrange
        var product = await CreateTestProduct();
        var order = new Order
        {
            Status = OrderStatus.Loading,
            ProductId = product.Id
        };
        var createdOrder = await _orderRepository.CreateAsync(order);

        try
        {
            // Act
            var result = await _orderRepository.GetByIdAsync(createdOrder.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createdOrder.Id, result.Id);
            Assert.Equal(OrderStatus.Loading, result.Status);
            Assert.NotNull(result.Product);
            Assert.Equal(product.Name, result.Product.Name);
        }
        finally
        {
            // Cleanup
            await _orderRepository.DeleteAsync(createdOrder.Id);
            await _productRepository.DeleteAsync(product.Id);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateOrder_WhenValidOrderProvided()
    {
        // Arrange
        var product = await CreateTestProduct();
        var order = new Order
        {
            Status = OrderStatus.NotStarted,
            ProductId = product.Id
        };
        var createdOrder = await _orderRepository.CreateAsync(order);
        var originalUpdatedDate = createdOrder.UpdatedDate;

        try
        {
            // Act
            await Task.Delay(10); // Ensure different timestamp
            createdOrder.Status = OrderStatus.InProgress;
            var result = await _orderRepository.UpdateAsync(createdOrder);

            // Assert
            Assert.Equal(OrderStatus.InProgress, result.Status);
            Assert.True(result.UpdatedDate > originalUpdatedDate);
            
            var updatedOrder = await _orderRepository.GetByIdAsync(createdOrder.Id);
            Assert.Equal(OrderStatus.InProgress, updatedOrder?.Status);
        }
        finally
        {
            // Cleanup
            await _orderRepository.DeleteAsync(createdOrder.Id);
            await _productRepository.DeleteAsync(product.Id);
        }
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteOrder_WhenOrderExists()
    {
        // Arrange
        var product = await CreateTestProduct();
        var order = new Order
        {
            Status = OrderStatus.NotStarted,
            ProductId = product.Id
        };
        var createdOrder = await _orderRepository.CreateAsync(order);

        try
        {
            // Act
            var result = await _orderRepository.DeleteAsync(createdOrder.Id);

            // Assert
            Assert.True(result);
            
            var deletedOrder = await _orderRepository.GetByIdAsync(createdOrder.Id);
            Assert.Null(deletedOrder);
        }
        finally
        {
            await _productRepository.DeleteAsync(product.Id);
        }
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenOrderDoesNotExist()
    {
        // Act
        var result = await _orderRepository.DeleteAsync(999999);

        // Assert
        Assert.False(result);
    }
}
