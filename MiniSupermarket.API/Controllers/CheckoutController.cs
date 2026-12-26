/*
 * Họ tên sinh viên: Lê Trường Giang
 * Mã sinh viên: 2124110226
 * Mô tả: API thanh toán POS và hủy đơn hàng bảo vệ bởi SqlTransaction
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CheckoutController(IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection.");

    [HttpPost]
    public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto? request)
    {
        if (request is null || request.Items is null || request.Items.Count == 0)
            return BadRequest(new { success = false, message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });

        if (string.IsNullOrWhiteSpace(request.CashierUsername))
            return BadRequest(new { success = false, message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });

        if (request.CustomerId is <= 0)
            return BadRequest(new { success = false, message = "CustomerId phải lớn hơn 0 hoặc để null nếu là khách vãng lai." });

        if (request.Items.Any(item => item is null || item.ProductId <= 0 || item.Quantity <= 0))
            return BadRequest(new { success = false, message = "Mỗi sản phẩm phải có ProductId và số lượng lớn hơn 0." });

        var groupedItems = new List<(int ProductId, int Quantity)>();
        try
        {
            groupedItems = request.Items
                .GroupBy(item => item.ProductId)
                .Select(group => (ProductId: group.Key, Quantity: checked(group.Sum(item => item.Quantity))))
                .ToList();
        }
        catch (OverflowException)
        {
            return BadRequest(new { success = false, message = "Tổng số lượng sản phẩm vượt giới hạn cho phép." });
        }

        var paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod.Trim();
        if (paymentMethod.Length > 30)
            return BadRequest(new { success = false, message = "Phương thức thanh toán không được vượt quá 30 ký tự." });

        using var connection = new SqlConnection(ConnectionString);
        try
        {
            connection.Open();
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { success = false, message = "Không thể kết nối SQL Server.", errorDetail = ex.Message });
        }

        using var transaction = connection.BeginTransaction();
        try
        {
            int userId;
            const string getUserSql = "SELECT UserId FROM Users WHERE Username = @Username AND IsActive = 1";
            using (var command = new SqlCommand(getUserSql, connection, transaction))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = request.CashierUsername.Trim();
                var userResult = command.ExecuteScalar();
                if (userResult is null || userResult == DBNull.Value)
                    throw new InvalidOperationException($"Tài khoản thu ngân '{request.CashierUsername}' không tồn tại hoặc đang bị khóa.");

                userId = Convert.ToInt32(userResult);
            }

            if (request.CustomerId.HasValue)
            {
                const string checkCustomerSql = "SELECT COUNT(1) FROM Customers WHERE CustomerId = @CustomerId";
                using var command = new SqlCommand(checkCustomerSql, connection, transaction);
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId.Value;
                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    throw new InvalidOperationException($"Không tìm thấy khách hàng ID = {request.CustomerId.Value}.");
            }

            var orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            const string insertOrderSql = @"
                INSERT INTO Orders (OrderCode, OrderDate, UserId, CustomerId, TotalAmount, PaymentMethod, Status)
                OUTPUT INSERTED.OrderId
                VALUES (@OrderCode, GETDATE(), @UserId, @CustomerId, @TotalAmount, @PaymentMethod, @Status)";

            int orderId;
            using (var command = new SqlCommand(insertOrderSql, connection, transaction))
            {
                command.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 30).Value = orderCode;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = (object?)request.CustomerId ?? DBNull.Value;
                AddMoneyParameter(command, "@TotalAmount", 0m);
                command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 30).Value = paymentMethod;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = "Hoàn thành";
                orderId = Convert.ToInt32(command.ExecuteScalar());
            }

            decimal finalAmount = 0m;
            var totalItems = 0;
            foreach (var item in groupedItems)
            {
                const string getProductSql = @"
                    SELECT ProductName, Price, StockQuantity
                    FROM Products WITH (UPDLOCK, HOLDLOCK)
                    WHERE ProductId = @ProductId";

                string productName;
                decimal dbPrice;
                int currentStock;
                using (var command = new SqlCommand(getProductSql, connection, transaction))
                {
                    command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    using var reader = command.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");

                    productName = reader["ProductName"].ToString() ?? string.Empty;
                    dbPrice = Convert.ToDecimal(reader["Price"]);
                    currentStock = Convert.ToInt32(reader["StockQuantity"]);
                }

                if (currentStock < item.Quantity)
                    throw new InvalidOperationException($"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! Tồn kho: {currentStock}, yêu cầu: {item.Quantity}.");

                var subTotal = checked(dbPrice * item.Quantity);
                finalAmount = checked(finalAmount + subTotal);
                totalItems = checked(totalItems + item.Quantity);

                const string insertDetailSql = @"
                    INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, SubTotal)
                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @SubTotal)";
                using (var command = new SqlCommand(insertDetailSql, connection, transaction))
                {
                    command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                    AddMoneyParameter(command, "@UnitPrice", dbPrice);
                    AddMoneyParameter(command, "@SubTotal", subTotal);
                    command.ExecuteNonQuery();
                }

                const string updateStockSql = @"
                    UPDATE Products
                    SET StockQuantity = StockQuantity - @Qty
                    WHERE ProductId = @ProductId AND StockQuantity >= @Qty";
                using (var command = new SqlCommand(updateStockSql, connection, transaction))
                {
                    command.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                    command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException($"Tồn kho sản phẩm '{productName}' vừa thay đổi; vui lòng thử thanh toán lại.");
                }
            }

            const string updateOrderSql = "UPDATE Orders SET TotalAmount = @TotalAmount WHERE OrderId = @OrderId";
            using (var command = new SqlCommand(updateOrderSql, connection, transaction))
            {
                AddMoneyParameter(command, "@TotalAmount", finalAmount);
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                command.ExecuteNonQuery();
            }

            var rewardPoints = (int)(finalAmount / 10000m);
            if (request.CustomerId.HasValue && rewardPoints > 0)
            {
                const string updatePointsSql = @"
                    UPDATE Customers
                    SET RewardPoints = RewardPoints + @Points
                    WHERE CustomerId = @CustomerId";
                using var command = new SqlCommand(updatePointsSql, connection, transaction);
                command.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId.Value;
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            return Ok(new
            {
                success = true,
                message = "Thanh toán hóa đơn POS thành công!",
                orderId,
                orderCode,
                totalItems,
                finalAmount,
                rewardPointsAdded = request.CustomerId.HasValue ? rewardPoints : 0
            });
        }
        catch (InvalidOperationException ex)
        {
            return RollbackAndRespond(transaction, ex.Message, 400);
        }
        catch (OverflowException ex)
        {
            return RollbackAndRespond(transaction, "Giá trị thanh toán vượt giới hạn cho phép: " + ex.Message, 400);
        }
        catch (SqlException ex)
        {
            return RollbackAndRespond(transaction, "Lỗi SQL khi thanh toán hóa đơn.", 500, ex.Message);
        }
    }

    [HttpDelete("cancel/{orderId:int}")]
    public IActionResult CancelOrder(int orderId)
    {
        if (orderId <= 0)
            return BadRequest(new { success = false, message = "OrderId phải lớn hơn 0." });

        using var connection = new SqlConnection(ConnectionString);
        try
        {
            connection.Open();
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new { success = false, message = "Không thể kết nối SQL Server.", errorDetail = ex.Message });
        }

        using var transaction = connection.BeginTransaction();
        try
        {
            int? customerId = null;
            int pointsToDeduct;
            const string getOrderSql = @"
                SELECT CustomerId, TotalAmount
                FROM Orders WITH (UPDLOCK, HOLDLOCK)
                WHERE OrderId = @OrderId";
            using (var command = new SqlCommand(getOrderSql, connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                using var reader = command.ExecuteReader();
                if (!reader.Read())
                    throw new KeyNotFoundException($"Không tìm thấy hóa đơn ID = {orderId} để hủy.");

                if (reader["CustomerId"] != DBNull.Value)
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                pointsToDeduct = (int)(Convert.ToDecimal(reader["TotalAmount"]) / 10000m);
            }

            var itemsToRestore = new List<(int ProductId, int Quantity)>();
            const string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
            using (var command = new SqlCommand(getDetailsSql, connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                using var reader = command.ExecuteReader();
                while (reader.Read())
                    itemsToRestore.Add((Convert.ToInt32(reader["ProductId"]), Convert.ToInt32(reader["Quantity"])));
            }

            const string restoreStockSql = @"
                UPDATE Products
                SET StockQuantity = StockQuantity + @Qty
                WHERE ProductId = @ProductId";
            foreach (var item in itemsToRestore)
            {
                using var command = new SqlCommand(restoreStockSql, connection, transaction);
                command.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"Không thể hoàn trả tồn kho sản phẩm ID = {item.ProductId}.");
            }

            if (customerId.HasValue && pointsToDeduct > 0)
            {
                const string deductPointsSql = @"
                    UPDATE Customers
                    SET RewardPoints = CASE WHEN RewardPoints >= @Points THEN RewardPoints - @Points ELSE 0 END
                    WHERE CustomerId = @CustomerId";
                using var command = new SqlCommand(deductPointsSql, connection, transaction);
                command.Parameters.Add("@Points", SqlDbType.Int).Value = pointsToDeduct;
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId.Value;
                command.ExecuteNonQuery();
            }

            using (var command = new SqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                command.ExecuteNonQuery();
            }

            using (var command = new SqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection, transaction))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"Hóa đơn ID = {orderId} không còn tồn tại để hủy.");
            }

            transaction.Commit();
            return Ok(new
            {
                success = true,
                message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả tồn kho."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return RollbackAndRespond(transaction, ex.Message, 404);
        }
        catch (InvalidOperationException ex)
        {
            return RollbackAndRespond(transaction, ex.Message, 400);
        }
        catch (SqlException ex)
        {
            return RollbackAndRespond(transaction, "Lỗi SQL khi hủy hóa đơn.", 500, ex.Message);
        }
    }

    private IActionResult RollbackAndRespond(SqlTransaction transaction, string message, int statusCode, string? errorDetail = null)
    {
        try
        {
            transaction.Rollback();
        }
        catch (Exception rollbackException)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Giao dịch thất bại và không thể xác nhận Rollback.",
                errorDetail,
                rollbackError = rollbackException.Message
            });
        }

        return StatusCode(statusCode, new
        {
            success = false,
            message,
            errorDetail
        });
    }

    private static void AddMoneyParameter(SqlCommand command, string name, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 18;
        parameter.Scale = 2;
        parameter.Value = value;
    }
}
