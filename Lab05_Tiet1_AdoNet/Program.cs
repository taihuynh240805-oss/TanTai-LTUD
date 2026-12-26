/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167 - Lớp: CCQ2411E
 * Đề tài: Bách hóa Mini Hồng Phát - Quản lý Kho & Thanh toán Điện tử
 * Mô tả: Menu điều hướng thực hành ADO.NET thuần (Tiết 1 & Tiết 4 - Buổi 5)
 */

using System.Text;
using System.Text.Json;
using Lab05_Tiet1_AdoNet.Exercises;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

string connString = ResolveConnectionString();

while (true)
{
    Console.WriteLine("\n======================================================================");
    Console.WriteLine("   THỰC HÀNH ADO.NET NÂNG CAO - BÁCH HÓA MINI HỒNG PHÁT (BUỔI 5)");
    Console.WriteLine("   SV: Huỳnh Tấn Tài - MSSV: 2124110167 - Lớp: CCQ2411E");
    Console.WriteLine("======================================================================");
    Console.WriteLine("1. Bài 1 (Tiết 1): Đếm tổng số mặt hàng trong kho (ExecuteScalar)");
    Console.WriteLine("2. Bài 2 (Tiết 1): Cập nhật tồn kho an toàn (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3 (Tiết 1): Duyệt danh sách sản phẩm (SqlDataReader - Forward-Only)");
    Console.WriteLine("4. Bài 4 (Tiết 4): Mô phỏng SqlTransaction & Tự động Rollback khi hết kho");
    Console.WriteLine("0. Thoát chương trình");
    Console.Write("-> Chọn bài thực hành (0-4): ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            Bai1_DemSanPham_Scalar.Run(connString);
            break;
        case "2":
            Bai2_CapNhatTonKho_NonQuery.Run(connString);
            break;
        case "3":
            Bai3_DocDanhSach_DataReader.Run(connString);
            break;
        case "4":
            Bai4_MoPhongTransaction_Rollback.Run(connString);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("-> Lựa chọn không hợp lệ, vui lòng nhập từ 0 đến 4.");
            break;
    }
}

static string ResolveConnectionString()
{
    // Tự động đọc chuỗi kết nối DefaultConnection từ MiniSupermarket.API/appsettings.json để đồng bộ 100%
    string? dir = AppContext.BaseDirectory;
    while (!string.IsNullOrEmpty(dir))
    {
        string candidate = Path.Combine(dir, "MiniSupermarket.API", "appsettings.json");
        if (File.Exists(candidate))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(candidate));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csNode) &&
                    csNode.TryGetProperty("DefaultConnection", out var defConn) &&
                    !string.IsNullOrWhiteSpace(defConn.GetString()))
                {
                    return defConn.GetString()!;
                }
            }
            catch
            {
                // Dùng chuỗi mặc định nếu đọc JSON gặp lỗi
            }
        }
        dir = Directory.GetParent(dir)?.FullName;
    }

    return "Server=.;Database=TanTai_HongPhatMiniDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";
}
