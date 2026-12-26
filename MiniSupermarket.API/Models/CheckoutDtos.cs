/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167 - Lớp: CCQ2411E
 * Mô tả: Các lớp DTO phục vụ nghiệp vụ thanh toán giỏ hàng POS qua ADO.NET SqlTransaction (Buổi 5 - Tiết 5)
 */

namespace MiniSupermarket.API.Models
{
    // DTO biểu diễn từng dòng sản phẩm trong giỏ hàng
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO nhận yêu cầu thanh toán tổng thể từ máy POS
    public class CheckoutRequestDto
    {
        // Tài khoản thu ngân đang đứng ca trực
        public string CashierUsername { get; set; } = string.Empty;

        // Mã định danh khách hàng (nếu là khách vãng lai, truyền CustomerId = 15)
        public int CustomerId { get; set; } = 15;

        // Danh sách các món hàng cần thanh toán
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
