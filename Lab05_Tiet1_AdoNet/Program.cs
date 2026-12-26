using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string connString = "Server=(localdb)\\MSSQLLocalDB;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - BUỔI 5 (TIẾT 1 & TIẾT 4) ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách sản phẩm (SqlDataReader)");
    Console.WriteLine("4. Tiết 4: Mô phỏng SqlTransaction & Rollback");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Bai4_MoPhongTransaction.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
