/*
 * Họ tên sinh viên: Lê Trường Giang
 * Mã sinh viên: 2124110226
 * Mô tả: Controller ADO.NET thuần - Tra cứu mã vạch (SqlDataReader) & DataTable (Disconnected)
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

public class ProductLookupDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

[Route("api/ado-products")]
[ApiController]
public class AdoProductController(IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection.");

    [HttpGet("barcode/{barcode}")]
    public IActionResult GetProductByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return BadRequest(new { message = "Mã vạch không được để trống!" });

        using var connection = new SqlConnection(ConnectionString);
        const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                               FROM Products
                               WHERE Barcode = @Barcode";
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return Ok(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                    Price = Convert.ToDecimal(reader["Price"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                });
            }
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
    }

    [HttpGet("disconnected-cache")]
    public IActionResult GetProductsDisconnected()
    {
        var productTable = new DataTable("CachedProducts");

        using (var connection = new SqlConnection(ConnectionString))
        {
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM Products
                                   ORDER BY ProductId ASC";
            using var command = new SqlCommand(query, connection);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(productTable);
        }

        var resultList = new List<ProductLookupDto>();
        foreach (DataRow row in productTable.Rows)
        {
            resultList.Add(new ProductLookupDto
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Barcode = row["Barcode"] == DBNull.Value ? string.Empty : row["Barcode"].ToString()!,
                ProductName = row["ProductName"] == DBNull.Value ? string.Empty : row["ProductName"].ToString()!,
                Price = Convert.ToDecimal(row["Price"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"])
            });
        }

        return Ok(new
        {
            totalLoaded = productTable.Rows.Count,
            cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            data = resultList
        });
    }

    [HttpGet("filter-stock")]
    public IActionResult FilterLowStock([FromQuery] int minStock = 50)
    {
        var list = new List<ProductLookupDto>();
        using var connection = new SqlConnection(ConnectionString);
        const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                               FROM Products
                               WHERE StockQuantity <= @MinStock
                               ORDER BY StockQuantity ASC";
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                    Price = Convert.ToDecimal(reader["Price"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                });
            }
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        return Ok(new { minStock, count = list.Count, data = list });
    }

    [HttpGet("count-by-category")]
    public IActionResult CountByCategory()
    {
        var table = new DataTable();
        using (var connection = new SqlConnection(ConnectionString))
        {
            const string query = @"SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS Total
                                   FROM Categories c
                                   LEFT JOIN Products p ON c.CategoryId = p.CategoryId
                                   GROUP BY c.CategoryId, c.CategoryName
                                   ORDER BY c.CategoryId ASC";
            using var command = new SqlCommand(query, connection);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
        }

        var result = new List<object>();
        foreach (DataRow row in table.Rows)
        {
            result.Add(new
            {
                categoryId = Convert.ToInt32(row["CategoryId"]),
                categoryName = row["CategoryName"].ToString(),
                totalProducts = Convert.ToInt32(row["Total"])
            });
        }

        return Ok(result);
    }
}
