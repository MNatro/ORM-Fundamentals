using Microsoft.EntityFrameworkCore;
using ORM.Common.DTOs;
using ORM.Common.Enums;
using ORM.Common.Models;
using ORM.EntityFramework.Data;
using ORM.EntityFramework.Repositories;
using Xunit;

namespace ORM.Tests.EntityFramework;

public class OrderRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly OrderRepository _orderRepository;
    private readonly ProductRepository _productRepository;

    public OrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _orderRepository = new OrderRepository(_context);
        _productRepository = new ProductRepository(_context);
    }

    private async Task<Product> CreateTestProduct()
    {
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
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

        // Act
        var result = await _orderRepository.CreateAsync(order);

        // Assert
        Assert.NotEqual(0, result.Id);
        Assert.Equal(OrderStatus.NotStarted, result.Status);
        Assert.Equal(product.Id, result.ProductId);
        Assert.True(result.CreatedDate > DateTime.MinValue);
        Assert.True(result.UpdatedDate > DateTime.MinValue);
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
        await _orderRepository.CreateAsync(order);

        // Act
        var result = await _orderRepository.GetByIdAsync(order.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
        Assert.Equal(OrderStatus.Loading, result.Status);
        Assert.NotNull(result.Product);
        Assert.Equal(product.Name, result.Product.Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllOrders()
    {
        // Arrange
        var product = await CreateTestProduct();
        var order1 = new Order { Status = OrderStatus.NotStarted, ProductId = product.Id };
        var order2 = new Order { Status = OrderStatus.Loading, ProductId = product.Id };
        
        await _orderRepository.CreateAsync(order1);
        await _orderRepository.CreateAsync(order2);

        // Act
        var result = await _orderRepository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, o => Assert.NotNull(o.Product));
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
        await _orderRepository.CreateAsync(order);
        var originalUpdatedDate = order.UpdatedDate;

        // Act
        await Task.Delay(10); // Ensure different timestamp
        order.Status = OrderStatus.InProgress;
        var result = await _orderRepository.UpdateAsync(order);

        // Assert
        Assert.Equal(OrderStatus.InProgress, result.Status);
        Assert.True(result.UpdatedDate > originalUpdatedDate);
        
        var updatedOrder = await _orderRepository.GetByIdAsync(order.Id);
        Assert.Equal(OrderStatus.InProgress, updatedOrder?.Status);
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
        await _orderRepository.CreateAsync(order);

        // Act
        var result = await _orderRepository.DeleteAsync(order.Id);

        // Assert
        Assert.True(result);
        
        var deletedOrder = await _orderRepository.GetByIdAsync(order.Id);
        Assert.Null(deletedOrder);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenOrderDoesNotExist()
    {
        // Act
        var result = await _orderRepository.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
