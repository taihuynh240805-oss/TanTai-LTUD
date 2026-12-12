using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & Đồ ăn vặt", "Snack khoai tây, bánh quy bơ, kẹo trái cây" },
                    { 2, "Nước giải khát & Trà", "Nước ngọt lon, nước khoáng thiên nhiên, trà xanh đóng chai" },
                    { 3, "Sữa & Sản phẩm từ sữa", "Sữa tươi tiệt trùng, sữa đặc, sữa chua ăn, phô mai lát" },
                    { 4, "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, hủ tiếu, phở khô, cháo gói dinh dưỡng" },
                    { 5, "Gia vị & Dầu ăn", "Nước mắm cá cơm, hạt nêm, dầu ăn nguyên chất, muối i-ốt" },
                    { 6, "Đồ hộp & Chế biến sẵn", "Cá hộp sốt cà, thịt heo hầm hộp, pate gan, xúc xích ăn liền" },
                    { 7, "Hóa phẩm tẩy rửa", "Nước giặt xả, nước lau sàn nhà, nước rửa chén, bột tẩy" },
                    { 8, "Chăm sóc cá nhân", "Dầu gội đầu, sữa tắm dưỡng ẩm, kem đánh răng, xà phòng" },
                    { 9, "Đồ gia dụng tiện ích", "Màng bọc thực phẩm, túi rác sinh học, khăn giấy rút, pin tiểu" },
                    { 10, "Rau củ tươi sạch", "Cà chua bi, rau cải xanh, khoai tây, cà rốt Đà Lạt" },
                    { 11, "Thịt tươi & Thủy sản", "Thịt ba chỉ heo, ức gà phi lê, cá phi lê tươi sống" },
                    { 12, "Thực phẩm đông lạnh", "Bánh bao nhân thịt, há cảo hấp, cá viên, bò viên chiên" },
                    { 13, "Cà phê & Ngũ cốc", "Cà phê hòa tan 3in1, bột yến mạch, bột ngũ cốc dinh dưỡng" },
                    { 14, "Văn phòng phẩm mini", "Bút bi bấm, vở viết học sinh, kéo cắt giấy văn phòng" },
                    { 15, "Vật tư đóng gói & POS", "Bao xốp quầy thu ngân, giấy in bill nhiệt K80, tem mã QR" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerName", "PhoneNumber", "Address", "RewardPoints", "MembershipRank" },
                values: new object[,]
                {
                    { 1, "Nguyễn Văn A", "0901122334", "123 Lê Lợi, Quận 1, TPHCM", 150, "Vàng" },
                    { 2, "Trần Thị B", "0918877665", "45 Điện Biên Phủ, Quận 3, TPHCM", 50, "Bạc" },
                    { 3, "Lê Văn C", "0983344556", "88 Quang Trung, Quận Gò Vấp, TPHCM", 10, "Chuẩn" },
                    { 4, "Phạm Hồng Nhung", "0988456789", "102 Xô Viết Nghệ Tĩnh, Quận Bình Thạnh, TPHCM", 520, "Bạch Kim" },
                    { 5, "Võ Thành Nam", "0909567890", "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", 80, "Chuẩn" },
                    { 6, "Đỗ Thị Mỹ Duyên", "0933678901", "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", 210, "Bạc" },
                    { 7, "Hoàng Quốc Bảo", "0944789012", "312 Ba Tháng Hai, Quận 10, TPHCM", 15, "Chuẩn" },
                    { 8, "Bùi Lan Hương", "0966890123", "56 Nguyễn Thị Thập, Quận 7, TPHCM", 410, "Vàng" },
                    { 9, "Đặng Tuấn Kiệt", "0922901234", "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", 95, "Chuẩn" },
                    { 10, "Ngô Thanh Vân", "0971012345", "18 Hoàng Diệu, Quận 4, TPHCM", 650, "Bạch Kim" },
                    { 11, "Trương Đình Trọng", "0982123456", "405 Lê Văn Khương, Quận 12, TPHCM", 30, "Chuẩn" },
                    { 12, "Lý Mỹ Lệ", "0904234567", "123 Long Thuận, TP. Thủ Đức, TPHCM", 180, "Bạc" },
                    { 13, "Vũ Đức Thịnh", "0915345678", "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", 290, "Bạc" },
                    { 14, "Phan Bích Thủy", "0936456789", "142 Phạm Thế Hiển, Quận 8, TPHCM", 480, "Vàng" },
                    { 15, "Dương Gia Huy", "0977567890", "89 An Dương Vương, Quận 5, TPHCM", 0, "Chuẩn" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Username", "PasswordHash", "FullName", "Role", "IsActive" },
                values: new object[,]
                {
                    { 1, "admin", "admin@123", "Huỳnh Tấn Tài (Quản Trị Hồng Phát)", "Admin", true },
                    { 2, "manager01", "manager@123", "Trần Cửa Hàng Trưởng", "Admin", true },
                    { 3, "cashier01", "cashier@123", "Lê Thu Ngân 1", "Cashier", true },
                    { 4, "cashier02", "cashier@123", "Phạm Thu Ngân 2", "Cashier", true },
                    { 5, "cashier03", "cashier@123", "Hoàng Thu Ngân 3", "Cashier", true },
                    { 6, "cashier04", "cashier@123", "Vũ Thu Ngân 4", "Cashier", true },
                    { 7, "cashier05", "cashier@123", "Đỗ Thu Ngân 5", "Cashier", true },
                    { 8, "cashier06", "cashier@123", "Ngô Thu Ngân 6", "Cashier", true },
                    { 9, "cashier07", "cashier@123", "Bùi Thu Ngân 7", "Cashier", true },
                    { 10, "warehouse01", "wh@123", "Đặng Thủ Kho Hồng Phát 1", "Warehouse", true },
                    { 11, "warehouse02", "wh@123", "Trương Thủ Kho Hồng Phát 2", "Warehouse", true },
                    { 12, "warehouse03", "wh@123", "Lý Kiểm Kê Kho", "Warehouse", true },
                    { 13, "cashier08", "cashier@123", "Mai Thu Ngân 8", "Cashier", true },
                    { 14, "cashier", "123456", "Dương Thu Ngân Ca Chính", "Cashier", true },
                    { 15, "staff_lock", "lock@123", "Hồ Nhân Viên Nghỉ Việc", "Cashier", false }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "ProductName", "Price", "StockQuantity", "CategoryId" },
                values: new object[,]
                {
                    { 1, "893456789001", "Snack Khoai Tây O'Star Gói 60g", 12500m, 150, 1 },
                    { 2, "893456789002", "Bánh Quy Bơ Danisa Hộp Thiếc 454g", 135000m, 18, 1 },
                    { 3, "893456789003", "Kẹo Dẻo Chupa Chups Hương Trái Cây 90g", 15000m, 120, 1 },
                    { 4, "893456789004", "Bánh Chocopie Orion Hộp 12 Cái", 54000m, 60, 1 },
                    { 5, "893456789005", "Nước Ngọt Coca Cola Lon 320ml", 10000m, 320, 2 },
                    { 6, "893456789006", "Nước Khoáng Thiên Nhiên Lavie Chai 500ml", 6000m, 200, 2 },
                    { 7, "893456789007", "Trà Xanh Không Độ Chai 455ml", 11000m, 180, 2 },
                    { 8, "893456789008", "Nước Tăng Lực Red Bull Lon 250ml", 14500m, 150, 2 },
                    { 9, "893456789009", "Sữa Tươi Tiệt Trùng Vinamilk Có Đường 1L", 34500m, 85, 3 },
                    { 10, "893456789010", "Phô Mai Con Bò Cười Hộp 8 Miếng", 39000m, 60, 3 },
                    { 11, "893456789011", "Sữa Chua Ăn Vinamilk Có Đường Lốc 4 Hộp", 28000m, 95, 3 },
                    { 12, "893456789012", "Sữa Đặc Có Đường Ông Thọ Lon 380g", 26000m, 110, 3 },
                    { 13, "893456789013", "Mì Tôm Hảo Hảo Chua Cay Gói 75g", 4500m, 500, 4 },
                    { 14, "893456789014", "Phở Bò Đệ Nhất Gói 68g", 8500m, 140, 4 },
                    { 15, "893456789015", "Mì Trộn Tương Đen Koreno Gói 115g", 14000m, 80, 4 },
                    { 16, "893456789016", "Dầu Ăn Simply Nguyên Chất Can 2L", 125000m, 15, 5 },
                    { 17, "893456789017", "Nước Mắm Nam Ngư Đệ Nhị Chai 900ml", 30000m, 90, 5 },
                    { 18, "893456789018", "Hạt Nêm Knorr Từ Thịt Thăn Gói 400g", 36000m, 75, 5 },
                    { 19, "893456789019", "Cá Nục Sốt Cà Ba Cô Gái Hộp 155g", 19000m, 130, 6 },
                    { 20, "893456789020", "Nước Rửa Chén Sunlight Chanh Chai 750g", 29000m, 12, 7 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "OrderCode", "CreatedDate", "CustomerId", "CashierUsername", "TotalItems", "FinalAmount", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "HD20261001-001", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, "cashier01", 3, 57000m, 5 },
                    { 2, "HD20261001-002", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, "cashier01", 2, 145000m, 14 },
                    { 3, "HD20261001-003", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, "cashier02", 10, 45000m, 4 },
                    { 4, "HD20261002-001", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, "cashier02", 4, 138000m, 13 },
                    { 5, "HD20261002-002", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, "cashier03", 2, 69000m, 6 },
                    { 6, "HD20261003-001", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, "cashier03", 1, 53500m, 5 },
                    { 7, "HD20261003-002", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, "cashier04", 5, 30000m, 3 },
                    { 8, "HD20261004-001", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, "cashier04", 2, 155000m, 15 },
                    { 9, "HD20261004-002", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, "cashier05", 3, 41000m, 4 },
                    { 10, "HD20261005-001", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, "cashier05", 4, 168000m, 16 },
                    { 11, "HD20261005-002", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, "cashier06", 8, 36000m, 3 },
                    { 12, "HD20261006-001", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, "cashier06", 2, 108000m, 10 },
                    { 13, "HD20261006-002", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, "cashier07", 3, 78000m, 7 },
                    { 14, "HD20261007-001", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, "cashier07", 1, 125000m, 12 },
                    { 15, "HD20261007-002", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, "cashier", 4, 40000m, 4 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice", "LineTotal" },
                values: new object[,]
                {
                    { 1, 1, 5, 1, 10000m, 10000m },
                    { 2, 1, 1, 1, 12500m, 12500m },
                    { 3, 1, 9, 1, 34500m, 34500m },
                    { 4, 2, 2, 1, 135000m, 135000m },
                    { 5, 2, 5, 1, 10000m, 10000m },
                    { 6, 3, 13, 10, 4500m, 45000m },
                    { 7, 4, 9, 4, 34500m, 138000m },
                    { 8, 5, 9, 1, 34500m, 34500m },
                    { 9, 5, 10, 1, 34500m, 34500m },
                    { 10, 6, 4, 1, 53500m, 53500m },
                    { 11, 7, 6, 5, 6000m, 30000m },
                    { 12, 8, 16, 1, 125000m, 125000m },
                    { 13, 8, 17, 1, 30000m, 30000m },
                    { 14, 9, 3, 2, 15000m, 30000m },
                    { 15, 9, 7, 1, 11000m, 11000m },
                    { 16, 10, 4, 2, 54000m, 108000m },
                    { 17, 10, 18, 2, 30000m, 60000m },
                    { 18, 14, 16, 1, 125000m, 125000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "OrderDetails");
            migrationBuilder.DropTable(name: "Orders");
            migrationBuilder.DropTable(name: "Products");
            migrationBuilder.DropTable(name: "Categories");
            migrationBuilder.DropTable(name: "Customers");
            migrationBuilder.DropTable(name: "Users");
        }
    }
}
