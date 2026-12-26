using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (SqlDataReader) ===");
        using var connection = new SqlConnection(connString);
        try
        {
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM Products
                                   ORDER BY ProductId ASC";
            using var command = new SqlCommand(query, connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            Console.WriteLine(new string('-', 92));
            Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-15} | {"TÊN SẢN PHẨM",-36} | {"ĐƠN GIÁ",12} | {"TỒN",6}");
            Console.WriteLine(new string('-', 92));

            int count = 0;
            while (reader.Read())
            {
                count++;
                int id = reader.GetInt32(reader.GetOrdinal("ProductId"));
                string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                decimal price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]);
                int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                Console.WriteLine($"{id,-6} | {barcode,-15} | {name,-36} | {price,12:N0} | {stock,6}");
            }

            Console.WriteLine(new string('-', 92));
            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: {ex.Message}");
        }
    }
}
