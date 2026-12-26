/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167
 * Mô tả: Chương trình kiểm chứng cơ chế ACID & Rollback của SqlTransaction (Tiết 4 - Buổi 5)
 */

using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_MoPhongTransaction_Rollback
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== TIẾT 4: THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (CHUẨN ACID & ROLLBACK) ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    connection.Open();

                    int stockBefore = GetProductStock(connection, null, 1);
                    Console.WriteLine($"-> Tồn kho ban đầu của Sản phẩm ID = 1 trước giao dịch: {stockBefore}");

                    // 1. Khởi tạo Transaction bảo vệ chuỗi thao tác
                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        Console.WriteLine("-> Bắt đầu phiên giao dịch (BeginTransaction)...");

                        // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                        string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                        using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@Qty", 5);
                            cmd1.Parameters.AddWithValue("@Id", 1);
                            int r1 = cmd1.ExecuteNonQuery();
                            int tempStock = GetProductStock(connection, transaction, 1);
                            Console.WriteLine($"-> Bước 1: Đã trừ tạm 5 đơn vị SP 1 (Số dòng tác động: {r1}, tồn tạm trong phiên: {tempStock}).");
                        }

                        // 3. Thao tác 2: Giả lập mặt hàng thứ 2 trong giỏ bị thiếu tồn kho -> Ném ngoại lệ
                        Console.WriteLine("-> Bước 2: Kiểm tra mặt hàng thứ 2 trong giỏ hàng...");
                        bool isInventoryShortage = true;
                        if (isInventoryShortage)
                        {
                            throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                        }

                        // 4. Nếu không có lỗi thì mới Commit
                        transaction.Commit();
                        Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                    }
                    catch (Exception ex)
                    {
                        // 5. Khi bắt được lỗi -> Lập tức Rollback khôi phục toàn bộ về nguyên trạng
                        Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả an toàn!");
                    }

                    int stockAfter = GetProductStock(connection, null, 1);
                    Console.WriteLine($"-> Đối soát lại tồn kho SP 1 sau khi Rollback: {stockAfter} (Khớp 100% ban đầu = {stockBefore})!");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }

        private static int GetProductStock(SqlConnection conn, SqlTransaction? trans, int productId)
        {
            const string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
            using var cmd = trans != null ? new SqlCommand(sql, conn, trans) : new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", productId);
            object? val = cmd.ExecuteScalar();
            return (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        }
    }
}
