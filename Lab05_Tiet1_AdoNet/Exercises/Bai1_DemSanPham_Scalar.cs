using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");
        using var connection = new SqlConnection(connString);
        try
        {
            const string query = "SELECT COUNT(*) FROM Products";
            using var command = new SqlCommand(query, connection);
            connection.Open();
            Console.WriteLine("-> Đã kết nối SQL Server.");

            object? result = command.ExecuteScalar();
            int totalCount = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            Console.WriteLine($"-> Tổng số mặt hàng trong kho: {totalCount} sản phẩm.");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: {ex.Message}");
        }
    }
}
