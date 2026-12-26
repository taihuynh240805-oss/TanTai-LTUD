using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai2_CapNhatTonKho_NonQuery
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 2: CẬP NHẬT TỒN KHO AN TOÀN (ExecuteNonQuery + SqlParameter) ===");

            Console.Write("Nhập ProductId cần cập nhật (VD: 1): ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("-> ProductId không hợp lệ.");
                return;
            }

            Console.Write("Nhập số lượng tồn kho mới (>= 0): ");
            if (!int.TryParse(Console.ReadLine(), out int newStock) || newStock < 0)
            {
                Console.WriteLine("-> Số lượng tồn kho phải là số nguyên >= 0.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    // Tuyệt đối không cộng chuỗi SQL để tránh SQL Injection
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";

                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        command.Parameters.Add("@Stock", SqlDbType.Int).Value = newStock;
                        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"-> Thành công: Đã cập nhật SP ID={productId} -> Tồn kho={newStock} ({rowsAffected} dòng).");
                        }
                        else
                        {
                            Console.WriteLine($"-> Không tìm thấy sản phẩm có ID={productId} để cập nhật (0 dòng tác động).");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }
    }
}
