/*
 * Họ tên sinh viên: Lê Trường Giang
 * Mã sinh viên: 2124110226
 * Mô tả: Controller ADO.NET gọi Stored Procedure xuất báo cáo doanh thu
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController(IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection.");

    [HttpGet("revenue-by-cashier")]
    public IActionResult GetRevenueByCashier()
    {
        var reportList = new List<CashierRevenueDto>();
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand("sp_GetRevenueByCashier", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                reportList.Add(new CashierRevenueDto
                {
                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                    TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
                });
            }
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
            });
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(item => item.TotalRevenue),
            data = reportList
        });
    }

    [HttpGet("revenue-by-date-range")]
    public IActionResult GetRevenueByDateRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        if (fromDate.Date > toDate.Date)
            return BadRequest(new { success = false, message = "fromDate phải nhỏ hơn hoặc bằng toDate." });

        var reportList = new List<CashierRevenueDto>();
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand("sp_GetRevenueByDateRange", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate.Date;

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                reportList.Add(new CashierRevenueDto
                {
                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                    TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
                });
            }
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { success = false, message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message });
        }

        return Ok(new
        {
            success = true,
            fromDate = fromDate.Date,
            toDate = toDate.Date,
            grandTotalRevenue = reportList.Sum(item => item.TotalRevenue),
            data = reportList
        });
    }

    [HttpGet("top-5-products")]
    public IActionResult GetTop5SellingProducts()
    {
        var list = new List<object>();
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand("sp_GetTop5SellingProducts", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new
                {
                    productId = Convert.ToInt32(reader["ProductId"]),
                    barcode = reader["Barcode"].ToString(),
                    productName = reader["ProductName"].ToString(),
                    totalQuantitySold = Convert.ToInt32(reader["TotalQuantitySold"]),
                    totalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                });
            }
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { success = false, message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message });
        }

        return Ok(new { success = true, data = list });
    }
}
