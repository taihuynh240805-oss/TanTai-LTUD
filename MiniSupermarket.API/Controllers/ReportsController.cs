/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167 - Lớp: CCQ2411E
 * Đề tài: Bách hóa Mini Hồng Phát - Quản lý Kho & Thanh toán Điện tử
 * Mô tả: Controller ADO.NET thực thi Stored Procedure xuất báo cáo ca bán lẻ (Buổi 5 - Tiết 3)
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // 1. GET: api/reports/revenue-by-cashier
        // Gọi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader (Tiết 3)
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    // Bắt buộc khai báo CommandType = StoredProcedure
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    TotalOrders = reader["TotalOrders"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalOrders"])
                                        : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                        : 0
                                };
                                reportList.Add(item);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // 2. BÀI TẬP MỞ RỘNG 3.1: GET api/reports/revenue-by-date-range
        // Gọi Stored Procedure có tham số sp_GetRevenueByDateRange (@FromDate, @ToDate)
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime start = (fromDate ?? new DateTime(2026, 10, 1)).Date;
            DateTime end = (toDate ?? DateTime.Today).Date.AddDays(1).AddSeconds(-1);

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = start;
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = end;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    TotalOrders = reader["TotalOrders"] != DBNull.Value ? Convert.ToInt32(reader["TotalOrders"]) : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { success = false, message = "Lỗi thực thi Stored Procedure: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // 3. BÀI TẬP MỞ RỘNG 3.2: GET api/reports/top5-selling-products
        // Gọi Stored Procedure sp_GetTop5SellingProducts phục vụ Dashboard Admin
        // =========================================================================
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                topProducts.Add(new TopSellingProductDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantitySold"]) : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { success = false, message = "Lỗi thực thi Stored Procedure: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = topProducts
            });
        }
    }
}
