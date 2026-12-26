/*
 * Họ tên sinh viên: Huỳnh Tấn Tài
 * Mã sinh viên: 2124110167 - Lớp: CCQ2411E
 * Đề tài: Bách hóa Mini Hồng Phát - Quản lý Kho & Thanh toán Điện tử
 * Mô tả: Controller ADO.NET thuần - Tra cứu mã vạch siêu tốc (SqlDataReader) & Lưu đệm DataTable (Buổi 5 - Tiết 2)
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    // DTO tra cứu sản phẩm cho quầy POS
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Constructor tiêm IConfiguration để đọc chuỗi kết nối từ appsettings.json
        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // THAO TÁC 1: TRA CỨU THEO MÃ VẠCH (CONNECTED MODE - SQLDATAREADER)
        // GET: api/ado-products/barcode/893456789001
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var productDto = new ProductLookupDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                };

                                return Ok(productDto);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // =========================================================================
        // THAO TÁC 2: TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DATATABLE & ADAPTER)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable productTable = new DataTable("CachedProducts");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 ORDER BY ProductId ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            // Fill(): Tự động Open -> Nạp toàn bộ vào DataTable trên RAM -> Tự động Close kết nối
                            adapter.Fill(productTable);
                        }
                        catch (SqlException ex)
                        {
                            return StatusCode(500, new { message = "Lỗi nạp DataTable từ SQL Server: " + ex.Message });
                        }
                    }
                }
            } // Tại đây kết nối vật lý tới SQL Server ĐÃ ĐÓNG HOÀN TOÀN

            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG 2.1: LỌC SẢN PHẨM THEO NGƯỠNG TỒN KHO (SQLDATAREADER)
        // GET: api/ado-products/filter-stock?minStock=50
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterProductsByStock([FromQuery] int minStock = 50)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var list = new List<ProductLookupDto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new ProductLookupDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                threshold = minStock,
                totalWarningItems = list.Count,
                data = list
            });
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG 2.2: ĐẾM SỐ LƯỢNG SẢN PHẨM THEO NHÓM DANH MỤC BẰNG DATATABLE
        // GET: api/ado-products/count-by-category
        // =========================================================================
        [HttpGet("count-by-category")]
        public IActionResult CountProductsByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable summaryTable = new DataTable("CategoryProductSummary");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS TotalProducts
                                 FROM Categories c
                                 LEFT JOIN Products p ON c.CategoryId = p.CategoryId
                                 GROUP BY c.CategoryId, c.CategoryName
                                 ORDER BY TotalProducts DESC, c.CategoryId ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            adapter.Fill(summaryTable);
                        }
                        catch (SqlException ex)
                        {
                            return StatusCode(500, new { message = "Lỗi thống kê DataTable: " + ex.Message });
                        }
                    }
                }
            }

            var items = new List<object>();
            foreach (DataRow row in summaryTable.Rows)
            {
                items.Add(new
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"].ToString() ?? string.Empty,
                    TotalProducts = Convert.ToInt32(row["TotalProducts"])
                });
            }

            return Ok(new
            {
                totalCategories = items.Count,
                data = items
            });
        }
    }
}
