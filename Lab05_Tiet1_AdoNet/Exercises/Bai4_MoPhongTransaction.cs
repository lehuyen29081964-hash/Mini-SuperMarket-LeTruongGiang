using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai4_MoPhongTransaction
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== TIẾT 4: THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (ROLLBACK) ===");
        using var connection = new SqlConnection(connString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            Console.WriteLine("-> Bắt đầu phiên giao dịch...");
            const string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
            using (var cmd1 = new SqlCommand(sqlStep1, connection, transaction))
            {
                cmd1.Parameters.Add("@Qty", SqlDbType.Int).Value = 5;
                cmd1.Parameters.Add("@Id", SqlDbType.Int).Value = 1;
                int r1 = cmd1.ExecuteNonQuery();
                Console.WriteLine($"-> Bước 1: Đã trừ tạm 5 tồn kho SP 1 (Số dòng tác động: {r1}).");
            }

            Console.WriteLine("-> Bước 2: Giả lập lỗi hết tồn kho ở sản phẩm thứ 2...");
            bool isInventoryShortage = true;
            if (isInventoryShortage)
            {
                throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
            }

            transaction.Commit();
            Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
            try
            {
                transaction.Rollback();
                Console.WriteLine("-> Đã kích hoạt transaction.Rollback()! Tồn kho SP 1 được hoàn trả nguyên vẹn.");
            }
            catch (Exception rollbackEx)
            {
                Console.WriteLine($"-> Lỗi nghiêm trọng khi Rollback: {rollbackEx.Message}");
            }
        }
    }
}
