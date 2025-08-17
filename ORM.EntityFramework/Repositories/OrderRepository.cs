using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ORM.Common.DTOs;
using ORM.Common.Enums;
using ORM.Common.Interfaces;
using ORM.Common.Models;
using ORM.EntityFramework.Data;

namespace ORM.EntityFramework.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        order.CreatedDate = DateTime.UtcNow;
        order.UpdatedDate = DateTime.UtcNow;
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.Product)
            .ToListAsync();
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        order.UpdatedDate = DateTime.UtcNow;
        _context.Entry(order).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Order>> GetFilteredOrdersAsync(OrderFilterDto filter)
    {
        // Use stored procedure for filtering
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@Month", (object?)filter.Month ?? DBNull.Value),
            new SqlParameter("@Year", (object?)filter.Year ?? DBNull.Value),
            new SqlParameter("@Status", filter.Status?.ToString() ?? (object)DBNull.Value),
            new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value)
        };

        var sql = "EXEC GetFilteredOrders @Month, @Year, @Status, @ProductId";
        
        return await _context.Orders
            .FromSqlRaw(sql, parameters.ToArray())
            .Include(o => o.Product)
            .ToListAsync();
    }

    public async Task<int> BulkDeleteOrdersAsync(BulkDeleteOrderDto filter)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@Month", (object?)filter.Month ?? DBNull.Value),
            new SqlParameter("@Year", (object?)filter.Year ?? DBNull.Value),
            new SqlParameter("@Status", filter.Status?.ToString() ?? (object)DBNull.Value),
            new SqlParameter("@ProductId", (object?)filter.ProductId ?? DBNull.Value)
        };

        var sql = "EXEC BulkDeleteOrders @Month, @Year, @Status, @ProductId";
        
        return await _context.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());
    }
}
