using ORM.Common.DTOs;
using ORM.Common.Models;

namespace ORM.Common.Interfaces;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product);
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}

public interface IOrderRepository
{
    Task<Order> CreateAsync(Order order);
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order> UpdateAsync(Order order);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Order>> GetFilteredOrdersAsync(OrderFilterDto filter);
    Task<int> BulkDeleteOrdersAsync(BulkDeleteOrderDto filter);
}
