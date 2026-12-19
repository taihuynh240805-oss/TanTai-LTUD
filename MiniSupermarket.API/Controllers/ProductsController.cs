using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ ALL: Lấy toàn bộ sản phẩm kèm tên nhóm hàng (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] string? keyword)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }

            var products = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(products);
        }

        // 2. READ BY ID: Lấy chi tiết sản phẩm theo ID (GET /api/products/{id})
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong kho!" });
            }

            return Ok(product);
        }

        // 3. TRA CỨU MÃ VẠCH TẠI QUẦY POS (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string cleanCode = barcode.Trim();
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.Barcode == cleanCode)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch '{cleanCode}'!" });
            }

            return Ok(product);
        }

        // 4. EAGER LOADING: Giữ tương thích endpoint Buổi 3 (GET /api/products/with-category)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetProductsWithCategory()
        {
            return await GetAll(null, null);
        }

        // 5. CẢNH BÁO TỒN KHO THẤP: Lọc các mặt hàng sắp hết trong kho (StockQuantity <= 20)
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts()
        {
            var lowStockItems = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.StockQuantity <= 20)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = true,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(lowStockItems);
        }

        // 6. CREATE: Thêm mới sản phẩm vào kho (Chỉ Admin và Warehouse được thao tác kho)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductSaveDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Barcode) || string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            if (dto.Price < 0 || dto.StockQuantity < 0)
            {
                return BadRequest(new { message = "Đơn giá và số lượng tồn kho không được âm!" });
            }

            string cleanBarcode = dto.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.Barcode == cleanBarcode))
            {
                return Conflict(new { message = $"Mã vạch '{cleanBarcode}' đã tồn tại trong kho!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại!" });
            }

            var newProduct = new Product
            {
                Barcode = cleanBarcode,
                ProductName = dto.ProductName.Trim(),
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 7. UPDATE: Cập nhật sản phẩm & tồn kho (Admin và Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductSaveDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Barcode) || string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });
            }

            string cleanBarcode = dto.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.ProductId != id && p.Barcode == cleanBarcode))
            {
                return Conflict(new { message = $"Mã vạch '{cleanBarcode}' đã thuộc về sản phẩm khác!" });
            }

            product.Barcode = cleanBarcode;
            product.ProductName = dto.ProductName.Trim();
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 8. DELETE: Xóa sản phẩm khỏi kho (Admin và Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            bool hasOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (hasOrders)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh trong hóa đơn bán hàng!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class ProductSaveDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }
}
