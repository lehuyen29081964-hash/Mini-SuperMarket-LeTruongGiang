using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai2_CapNhatTonKho_NonQuery
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 2: CẬP NHẬT TỒN KHO AN TOÀN (ExecuteNonQuery + SqlParameter) ===");
        Console.Write("Nhập ProductId cần cập nhật: ");
        if (!int.TryParse(Console.ReadLine(), out int productId))
        {
            Console.WriteLine("-> ProductId không hợp lệ.");
            return;
        }

        Console.Write("Nhập số lượng tồn kho mới: ");
        if (!int.TryParse(Console.ReadLine(), out int newStock) || newStock < 0)
        {
            Console.WriteLine("-> Số lượng tồn kho phải là số nguyên >= 0.");
            return;
        }

        using var connection = new SqlConnection(connString);
        try
        {
            const string updateSql = @"UPDATE Products
                                       SET StockQuantity = @Stock
                                       WHERE ProductId = @Id";
            using var command = new SqlCommand(updateSql, connection);
            command.Parameters.Add("@Stock", SqlDbType.Int).Value = newStock;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine(rowsAffected > 0
                ? $"-> Thành công: Đã cập nhật SP ID={productId} -> Tồn kho={newStock} ({rowsAffected} dòng)."
                : $"-> Không tìm thấy sản phẩm có ID={productId}.");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: {ex.Message}");
        }
    }
}
