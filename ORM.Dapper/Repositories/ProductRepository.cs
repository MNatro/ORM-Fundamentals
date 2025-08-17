using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using ORM.Common.Interfaces;
using ORM.Common.Models;

namespace ORM.Dapper.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<Product> CreateAsync(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            INSERT INTO Products (Name, Description, Weight, Height, Width, Length)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Description, @Weight, @Height, @Width, @Length)";
        
        product.Id = await connection.QuerySingleAsync<int>(sql, product);
        return product;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            SELECT p.*, o.*
            FROM Products p
            LEFT JOIN Orders o ON p.Id = o.ProductId
            WHERE p.Id = @Id";

        var productDictionary = new Dictionary<int, Product>();

        var result = await connection.QueryAsync<Product, Order, Product>(
            sql,
            (product, order) =>
            {
                if (!productDictionary.TryGetValue(product.Id, out var productEntry))
                {
                    productEntry = product;
                    productEntry.Orders = new List<Order>();
                    productDictionary.Add(productEntry.Id, productEntry);
                }

                if (order != null)
                {
                    productEntry.Orders.Add(order);
                }

                return productEntry;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return productDictionary.Values.FirstOrDefault();
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            SELECT p.*, o.*
            FROM Products p
            LEFT JOIN Orders o ON p.Id = o.ProductId
            ORDER BY p.Id";

        var productDictionary = new Dictionary<int, Product>();

        await connection.QueryAsync<Product, Order, Product>(
            sql,
            (product, order) =>
            {
                if (!productDictionary.TryGetValue(product.Id, out var productEntry))
                {
                    productEntry = product;
                    productEntry.Orders = new List<Order>();
                    productDictionary.Add(productEntry.Id, productEntry);
                }

                if (order != null)
                {
                    productEntry.Orders.Add(order);
                }

                return productEntry;
            },
            splitOn: "Id"
        );

        return productDictionary.Values;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"
            UPDATE Products 
            SET Name = @Name, Description = @Description, Weight = @Weight, 
                Height = @Height, Width = @Width, Length = @Length
            WHERE Id = @Id";

        await connection.ExecuteAsync(sql, product);
        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "DELETE FROM Products WHERE Id = @Id";
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
