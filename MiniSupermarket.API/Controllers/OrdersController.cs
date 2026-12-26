using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. THANH TOÁN HÓA ĐƠN TẠI QUẦY POS (POST /api/orders/checkout)
        // Cho phép Admin và Cashier thực hiện thanh toán, tự động trừ tồn kho và cộng điểm khách hàng
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] EfOrderCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống, không thể thanh toán!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Xác định khách hàng (nếu có nhập SĐT khách thành viên, nếu không thì dùng khách mặc định)
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    string phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                }

                if (customer == null)
                {
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == "0900000000")
                               ?? await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();

                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            CustomerName = "Khách vãng lai",
                            PhoneNumber = "0900000000",
                            Address = "Mua lẻ tại quầy POS Hồng Phát",
                            RewardPoints = 0,
                            MembershipRank = "Chuẩn"
                        };
                        _context.Customers.Add(customer);
                        await _context.SaveChangesAsync();
                    }
                }

                // Kiểm tra tồn kho và tính tổng tiền
                int totalItems = 0;
                decimal finalAmount = 0m;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm mã ID = {item.ProductId}!" });
                    }

                    if (item.Quantity <= 0)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Số lượng mua của '{product.ProductName}' không hợp lệ!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho, không đủ số lượng ({item.Quantity}) để bán!"
                        });
                    }

                    // Trừ số lượng tồn kho
                    product.StockQuantity -= item.Quantity;

                    decimal unitPrice = product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;
                    totalItems += item.Quantity;
                    finalAmount += lineTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                // Tích điểm thưởng (10.000đ = 1 điểm)
                int earnedPoints = (int)(finalAmount / 10000m);
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone) && customer.PhoneNumber != "0900000000")
                {
                    customer.RewardPoints += earnedPoints;
                    customer.MembershipRank = CalculateMembershipRank(customer.RewardPoints);
                }

                string orderCode = $"HD{DateTime.Now:yyyyMMdd-HHmmss}-{Random.Shared.Next(10, 99)}";
                string cashier = string.IsNullOrWhiteSpace(request.CashierUsername)
                    ? (User.Identity?.Name ?? "cashier01")
                    : request.CashierUsername.Trim();

                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = cashier,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = earnedPoints,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = $"Thanh toán thành công hóa đơn {orderCode}!",
                    order.OrderId,
                    order.OrderCode,
                    order.TotalItems,
                    order.FinalAmount,
                    EarnedPoints = earnedPoints,
                    CustomerName = customer.CustomerName
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi xử lý giao dịch thanh toán: " + ex.Message });
            }
        }

        // 2. BÁO CÁO DOANH THU NHANH THEO NGÀY (GET /api/orders/quick-report?date=yyyy-MM-dd)
        // Bảo vệ phân quyền phía Server: Chỉ Admin mới xem được số liệu tài chính (Bài tập mở rộng Buổi 4)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            DateTime targetDate = (date ?? DateTime.Today).Date;
            DateTime nextDate = targetDate.AddDays(1);

            var ordersInDay = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate)
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            int totalOrders = ordersInDay.Count;
            decimal totalRevenue = ordersInDay.Sum(o => o.FinalAmount);

            // Tìm mặt hàng bán chạy nhất trong ngày
            var bestSellerQuery = await _context.OrderDetails
                .AsNoTracking()
                .Where(od => od.Order != null && od.Order.CreatedDate >= targetDate && od.Order.CreatedDate < nextDate)
                .GroupBy(od => new
                {
                    od.ProductId,
                    ProductName = od.Product != null ? od.Product.ProductName : "Sản phẩm #" + od.ProductId
                })
                .Select(g => new
                {
                    g.Key.ProductName,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .FirstOrDefaultAsync();

            string bestSellerText = bestSellerQuery != null
                ? $"{bestSellerQuery.ProductName} ({bestSellerQuery.TotalSold} SP)"
                : "Chưa có phát sinh";

            return Ok(new
            {
                ReportDate = targetDate.ToString("yyyy-MM-dd"),
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSellerText,
                Orders = ordersInDay
            });
        }

        private static string CalculateMembershipRank(int points)
        {
            if (points >= 500) return "Bạch Kim";
            if (points >= 300) return "Vàng";
            if (points >= 100) return "Bạc";
            return "Chuẩn";
        }
    }

    public class EfOrderCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<EfOrderCheckoutItemDto> Items { get; set; } = new();
    }

    public class EfOrderCheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
