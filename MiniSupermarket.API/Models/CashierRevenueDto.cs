/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167 - Lớp: CCQ2411E
 * Mô tả: Các lớp DTO hứng dữ liệu thống kê từ Stored Procedure trên SQL Server (Buổi 5 - Tiết 3)
 */

namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Tên đăng nhập của thu ngân chịu trách nhiệm ca bán
        public string CashierUsername { get; set; } = string.Empty;

        // Tổng số lượng đơn hàng thu ngân đã xử lý thành công
        public int TotalOrders { get; set; }

        // Tổng số tiền thu về cho siêu thị (VNĐ)
        public decimal TotalRevenue { get; set; }

        // Tổng điểm thưởng đã tích lũy cho khách hàng
        public int TotalPointsAwarded { get; set; }
    }

    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
