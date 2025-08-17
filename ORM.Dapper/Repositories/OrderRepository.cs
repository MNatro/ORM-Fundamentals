using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using ORM.Common.DTOs;
using ORM.Common.Enums;
using ORM.Common.Interfaces;
using ORM.Common.Models;

namespace ORM.Dapper.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        using var connection = new SqlConnection(_connectionString);
        order.CreatedDate = DateTime.UtcNow;
        order.UpdatedDate = DateTime.UtcNow;
        
        var sql = @"
            INSERT INTO Orders (Status, CreatedDate, UpdatedDate, ProductId)
            OUTPUT INSERTED.Id
            VALUES (@Status, @CreatedDate, @UpdatedDate, @ProductId)";
        
        order.Id = await connection.QuerySingleAsync<int>(sql, order);
        return order;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            SELECT o.*, p.*
            FROM Orders o
            INNER JOIN Products p ON o.ProductId = p.Id
            WHERE o.Id = @Id";

        var result = await connection.QueryAsync<Order, Product, Order>(
            sql,
            (order, product) =>
            {
                order.Product = product;
                return order;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return result.FirstOrDefault();
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            SELECT o.*, p.*
            FROM Orders o
            INNER JOIN Products p ON o.ProductId = p.Id
            ORDER BY o.Id";

        var result = await connection.QueryAsync<Order, Product, Order>(
            sql,
            (order, product) =>
            {
                order.Product = product;
                return order;
            },
            splitOn: "Id"
        );

        return result;
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        using var connection = new SqlConnection(_connectionString);
        order.UpdatedDate = DateTime.UtcNow;
        
        var sql = @"
            UPDATE Orders 
            SET Status = @Status, UpdatedDate = @UpdatedDate, ProductId = @ProductId
            WHERE Id = @Id";

        await connection.ExecuteAsync(sql, order);
        return order;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "DELETE FROM Orders WHERE Id = @Id";
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<Order>> GetFilteredOrdersAsync(OrderFilterDto filter)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("@Month", filter.Month);
        parameters.Add("@Year", filter.Year);
        parameters.Add("@Status", filter.Status?.ToString());
        parameters.Add("@ProductId", filter.ProductId);

        var result = await connection.QueryAsync<Order, Product, Order>(
            "GetFilteredOrders",
            (order, product) =>
            {
                order.Product = product;
                return order;
            },
            parameters,
            commandType: CommandType.StoredProcedure,
            splitOn: "Id"
        );

        return result;
    }

    public async Task<int> BulkDeleteOrdersAsync(BulkDeleteOrderDto filter)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("@Month", filter.Month);
        parameters.Add("@Year", filter.Year);
        parameters.Add("@Status", filter.Status?.ToString());
        parameters.Add("@ProductId", filter.ProductId);

        return await connection.ExecuteAsync(
            "BulkDeleteOrders",
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }
}
