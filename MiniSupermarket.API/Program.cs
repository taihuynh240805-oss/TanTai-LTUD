using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniSupermarket.API.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký DbContext kết nối SQL Server qua cơ chế Dependency Injection (Buổi 3)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Cấu hình dịch vụ xác thực JWT Bearer (Buổi 2)
var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };

    // Hỗ trợ linh hoạt trên Swagger UI: chấp nhận cả "Bearer <token>" lẫn chuỗi "<token>" thuần
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader))
            {
                if (authHeader.StartsWith("Bearer Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    context.Token = authHeader.Substring("Bearer Bearer ".Length).Trim();
                }
                else if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    context.Token = authHeader.Trim();
                }
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 3. Cấu hình Swagger UI kèm nút Authorize (ổ khóa)
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bách hóa Mini Hồng Phát API (EF Core & SQL Server)",
        Version = "v1",
        Description = "Giải pháp Quản lý Kho và Thanh toán Điện tử cho Cửa hàng Mini - SV: Huỳnh Tấn Tài (2124110167 - CCQ2411E)"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT Token theo định dạng: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Tự động áp dụng EF Core Migrations & đồng bộ tài khoản RBAC Buổi 4 ngay khi khởi chạy
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
        db.Database.Migrate();

        // Đảm bảo CSDL đã tồn tại từ Buổi 3 cũng có sẵn các tài khoản chuẩn Buổi 4 (admin01, ware01, cashier01 / 123456)
        if (!db.Users.Any(u => u.Username == "admin01"))
        {
            db.Users.Add(new MiniSupermarket.API.Models.User
            {
                Username = "admin01",
                PasswordHash = "123456",
                FullName = "Huỳnh Tấn Tài (Quản Trị Hồng Phát)",
                Role = "Admin",
                IsActive = true
            });
        }
        if (!db.Users.Any(u => u.Username == "ware01"))
        {
            db.Users.Add(new MiniSupermarket.API.Models.User
            {
                Username = "ware01",
                PasswordHash = "123456",
                FullName = "Ngô Quản Kho Hồng Phát",
                Role = "Warehouse",
                IsActive = true
            });
        }
        var cashier01 = db.Users.FirstOrDefault(u => u.Username == "cashier01");
        if (cashier01 == null)
        {
            db.Users.Add(new MiniSupermarket.API.Models.User
            {
                Username = "cashier01",
                PasswordHash = "123456",
                FullName = "Lê Thu Ngân",
                Role = "Cashier",
                IsActive = true
            });
        }
        // Đồng bộ địa chỉ 2 cấp mới sau sáp nhập của TP.HCM cho 15 khách hàng mẫu nếu CSDL cũ vẫn còn lưu tên Quận
        var mergedAddresses = new Dictionary<int, string>
        {
            [1] = "123 Lê Lợi, Phường Bến Thành, TP.HCM",
            [2] = "45 Điện Biên Phủ, Phường Xuân Hòa, TP.HCM",
            [3] = "88 Quang Trung, Phường Gò Vấp, TP.HCM",
            [4] = "102 Xô Viết Nghệ Tĩnh, Phường Thạnh Mỹ Tây, TP.HCM",
            [5] = "15 Phan Xích Long, Phường Cầu Kiệu, TP.HCM",
            [6] = "234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM",
            [7] = "312 Ba Tháng Hai, Phường Hòa Hưng, TP.HCM",
            [8] = "56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM",
            [9] = "79 Kinh Dương Vương, Phường An Lạc, TP.HCM",
            [10] = "18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM",
            [11] = "405 Lê Văn Khương, Phường Tân Thới Hiệp, TP.HCM",
            [12] = "123 Long Thuận, Phường Long Phước, TP.HCM",
            [13] = "67 Lũy Bán Bích, Phường Tân Phú, TP.HCM",
            [14] = "142 Phạm Thế Hiển, Phường Chánh Hưng, TP.HCM",
            [15] = "89 An Dương Vương, Phường An Đông, TP.HCM"
        };

        var legacyCustomers = db.Customers
            .Where(c => c.CustomerId >= 1 && c.CustomerId <= 15 && c.Address != null && (c.Address.Contains("Quận") || c.Address.Contains("Thủ Đức")))
            .ToList();
        foreach (var cust in legacyCustomers)
        {
            if (mergedAddresses.TryGetValue(cust.CustomerId, out var newAddr))
            {
                cust.Address = newAddr;
            }
        }

        db.SaveChanges();

        // Tự động khởi tạo 3 Stored Procedures của Buổi 5 (Tiết 3) để không bao giờ bị lỗi thiếu SP trên máy phòng thực hành
        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT
                    CashierUsername,
                    COUNT(OrderId) AS TotalOrders,
                    SUM(FinalAmount) AS TotalRevenue,
                    SUM(RewardPoints) AS TotalPointsAwarded
                FROM Orders
                GROUP BY CashierUsername
                ORDER BY TotalRevenue DESC;
            END");

        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
                @FromDate DATETIME,
                @ToDate DATETIME
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT
                    CashierUsername,
                    COUNT(OrderId) AS TotalOrders,
                    SUM(FinalAmount) AS TotalRevenue,
                    SUM(RewardPoints) AS TotalPointsAwarded
                FROM Orders
                WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
                GROUP BY CashierUsername
                ORDER BY TotalRevenue DESC;
            END");

        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT TOP 5
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    SUM(od.Quantity) AS TotalQuantitySold,
                    SUM(od.LineTotal) AS TotalRevenue
                FROM OrderDetails od
                INNER JOIN Products p ON od.ProductId = p.ProductId
                GROUP BY p.ProductId, p.Barcode, p.ProductName
                ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
            END");

        logger.LogInformation("Đã kết nối SQL Server, đồng bộ dữ liệu và khởi tạo đủ 3 Stored Procedures Buổi 5 thành công.");
    }
    catch (Exception ex)
    {
        logger.LogWarning("Chưa thể tự động đồng bộ SQL Server khi khởi động (hãy kiểm tra lại ConnectionStrings trong appsettings.json): {Message}", ex.Message);
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Bắt buộc gọi UseAuthentication() TRƯỚC UseAuthorization()
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
