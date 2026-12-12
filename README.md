# Giải pháp Quản lý Kho và Thanh toán Điện tử cho Cửa hàng Mini — Bách hóa Mini Hồng Phát

* **Học phần:** Lập trình Ứng dụng .NET Core (.NET 8.0)
* **Sinh viên thực hiện:** Huỳnh Tấn Tài — **MSSV:** `2124110167` — **Lớp:** `CCQ2411E` (STT: 62)
* **Phiên bản hiện tại (`buoi-3`):** Tích hợp **Microsoft SQL Server & Entity Framework Core 8.0 Code-First (Chuẩn 3NF – 6 Bảng cốt lõi & Data Seeding ≥ 15 dòng/bảng)** kết hợp **Bảo mật JWT & Phân quyền Vai trò**.

---

## 1. Giới thiệu tổng quan kiến trúc đồ án

Hệ thống phần mềm quản lý **Bách hóa Mini Hồng Phát** được thiết kế theo mô hình phân tầng **Client – Server** trên nền tảng **.NET 8.0**:

1. **`MiniSupermarket.API` (Backend – ASP.NET Core Web API + EF Core + SQL Server):**
   - **Tầng Dữ liệu (`Entity Framework Core 8.0 Code-First`):**
     - Thay thế hoàn toàn bộ nhớ tạm trên RAM bằng cơ sở dữ liệu quan hệ **SQL Server (`TanTai_HongPhatMiniDb`)** tuân thủ chuẩn hóa **3NF**.
     - Khởi tạo đầy đủ **6 thực thể (Models)** tương ứng 6 bảng cốt lõi của đồ án: **`Users`**, **`Categories`**, **`Products`**, **`Customers`**, **`Orders`**, **`OrderDetails`**.
     - Thiết lập **5 chỉ mục duy nhất (`Unique Index`)** chống trùng lặp dữ liệu cho `Username`, `CategoryName`, `Barcode`, `PhoneNumber`, `OrderCode`.
     - **Data Seeding tự động (`HasData`):** Nạp sẵn **98 bản ghi mẫu thực tế** ngay khi khởi tạo CSDL (`15 Users`, `15 Categories`, `20 Products`, `15 Customers`, `15 Orders`, `18 OrderDetails`).
     - Hỗ trợ tự động đồng bộ `db.Database.Migrate()` ngay khi khởi chạy ứng dụng cùng bộ mã nguồn `Migrations` chuẩn.
   - **Tầng Nghiệp vụ & Bảo mật (`JWT Authentication & Role Authorization`):**
     - `AuthController`: Xác thực đăng nhập trực tiếp từ bảng `dbo.Users` trên SQL Server (kiểm tra trạng thái hoạt động `IsActive`), cấp phát JWT Token (`HS256`) cho 3 vai trò: **`Admin`** (Quản trị), **`Cashier`** (Thu ngân POS), **`Warehouse`** (Thủ kho).
     - `CategoriesController` & `CustomersController`: Truy vấn SQL Server bất đồng bộ 100% (`async/await`, `AsNoTracking()`, `ToListAsync()`, `FindAsync()`, `SaveChangesAsync()`), kiểm tra ràng buộc khóa ngoại tồn kho và chống trùng dữ liệu (`409 Conflict`).
     - `ProductsController`: Truy vấn hàng hóa tồn kho kết hợp **Eager Loading (`.Include(p => p.Category)`)** và cảnh báo mặt hàng sắp hết tồn kho (`IsLowStock` khi `StockQuantity <= 20`).

2. **`MiniSupermarket.WinForms` (Frontend – Windows Forms App .NET 8.0):**
   - Giao diện mang thương hiệu **Bách hóa Mini Hồng Phát**, đăng nhập qua `FormLogin`, lưu trữ phiên làm việc (`SessionManager`) và đính kèm `Bearer Token` trong mọi yêu cầu `HttpClient`.
   - Đồng bộ dữ liệu **lưu trữ bền vững (Persistent Storage)** trực tiếp xuống ổ cứng SQL Server (tắt hoàn toàn phần mềm và Server rồi bật lại dữ liệu vẫn nguyên vẹn).
   - Phân quyền giao diện trực quan theo vai trò (`Admin` vs `Cashier` / `Warehouse`).

---

## 2. Sơ đồ 6 Bảng CSDL SQL Server (`TanTai_HongPhatMiniDb`) & Dữ liệu mồi

| STT | Tên bảng SQL (`dbo`) | Thực thể C# | Khóa chính / Khóa ngoại & Ràng buộc | Số dòng Seed Data |
| :-: | :--- | :--- | :--- | :-: |
| 1 | **`Users`** | `User.cs` | PK: `UserId` (`IDENTITY`), Unique: `Username` (`Admin`, `Cashier`, `Warehouse`) | **15 dòng** |
| 2 | **`Categories`** | `Category.cs` | PK: `CategoryId` (`IDENTITY`), Unique: `CategoryName` | **15 dòng** |
| 3 | **`Products`** | `Product.cs` | PK: `ProductId` (`IDENTITY`), FK: `CategoryId`, Unique: `Barcode`, `IsLowStock` | **20 dòng** |
| 4 | **`Customers`** | `Customer.cs` | PK: `CustomerId` (`IDENTITY`), Unique: `PhoneNumber` (`VARCHAR(15)`) | **15 dòng** |
| 5 | **`Orders`** | `Order.cs` | PK: `OrderId` (`IDENTITY`), FK: `CustomerId`, Unique: `OrderCode` | **15 dòng** |
| 6 | **`OrderDetails`** | `OrderDetail.cs` | PK: `OrderDetailId` (`IDENTITY`), FK: `OrderId`, `ProductId` | **18 dòng** |

---

## 3. Tài khoản nhân viên đăng nhập (từ bảng `dbo.Users` trên SQL Server)

| Tài khoản (`Username`) | Mật khẩu (`Password`) | Vai trò (`Role`) | Trạng thái | Ghi chú kiểm thử |
| :--- | :--- | :--- | :--- | :--- |
| `admin` | `admin@123` *(hoặc `123456`)* | **`Admin`** | Hoạt động | Huỳnh Tấn Tài – Toàn quyền quản trị Kho, Danh mục & Khách hàng |
| `cashier01` *(hoặc `cashier`)* | `cashier@123` *(`123456`)* | **`Cashier`** | Hoạt động | Nhân viên Thu ngân POS (bị khóa quyền Xóa danh mục & khách hàng) |
| `warehouse01` | `wh@123` | **`Warehouse`** | Hoạt động | Nhân viên Thủ kho Bách hóa Mini Hồng Phát |
| `staff_lock` | `lock@123` | `Cashier` | **Đã khóa (`0`)** | Kiểm thử chặn tài khoản nhân viên nghỉ việc (`401 Unauthorized`) |

---

## 4. Hướng dẫn cấu hình SQL Server & Khởi chạy chương trình

### Bước 1: Kiểm tra chuỗi kết nối trong `MiniSupermarket.API/appsettings.json`
Mặc định dự án cấu hình sẵn **Windows Authentication** (`Server=.;Database=TanTai_HongPhatMiniDb;Trusted_Connection=True;...`) giúp chạy ngay trên hầu hết máy cài SQL Server:
- Nếu máy dùng **SQL Server Express**, đổi `Server=.` thành `Server=.\SQLEXPRESS`.
- Nếu máy phòng thực hành yêu cầu đăng nhập bằng tài khoản **`sa`**, mở SSMS chạy `ALTER LOGIN sa WITH PASSWORD = '123456';` và copy giá trị dòng `"SaConnection"` đè lên `"DefaultConnection"` trong `appsettings.json`.

### Bước 2: Khởi tạo CSDL bằng EF Core Migrations (hoặc nhấn F5 tự động)
- **Cách 1 (Tự động):** Chỉ cần chọn cấu hình **"Chạy đồng thời API & WinForms"** và nhấn **F5** — `Program.cs` sẽ tự động thực thi `db.Database.Migrate()` tạo Database `TanTai_HongPhatMiniDb`, bảng `__EFMigrationsHistory`, đủ 6 bảng và nạp sẵn 98 dòng dữ liệu mẫu.
- **Cách 2 (Qua Package Manager Console trên Visual Studio):**
  Vào **Tools -> NuGet Package Manager -> Package Manager Console** (chọn Default project là `MiniSupermarket.API`) và gõ:
  ```powershell
  Update-Database
  ```

---

## 5. Kịch bản nghiệm thu Buổi 3 (10 điểm)

1. **Đối soát trên SQL Server Management Studio – SSMS (2 điểm):**
   - Mở database `TanTai_HongPhatMiniDb`, kiểm tra sự xuất hiện của đủ **6 bảng** (`Categories`, `Customers`, `Orders`, `OrderDetails`, `Products`, `Users`) + bảng `__EFMigrationsHistory`.
   - Chạy truy vấn kiểm tra số lượng Seed Data:
     ```sql
     SELECT COUNT(*) AS CategoriesCount FROM dbo.Categories; -- Kết quả: 15
     SELECT COUNT(*) AS CustomersCount  FROM dbo.Customers;  -- Kết quả: 15
     SELECT COUNT(*) AS UsersCount      FROM dbo.Users;      -- Kết quả: 15
     SELECT COUNT(*) AS OrdersCount     FROM dbo.Orders;     -- Kết quả: 15
     SELECT COUNT(*) AS ProductsCount   FROM dbo.Products;   -- Kết quả: 20
     ```
2. **Kiểm thử Swagger UI (`https://localhost:7123/swagger`) (4 điểm – Categories, Customers & Products):**
   - Đăng nhập `POST /api/auth/login` bằng `admin / admin@123`, dán Token vào nút **Authorize (ổ khóa)**.
   - Thực thi `GET`, `POST`, `PUT`, `DELETE`, `GET /search` trên cả **Categories** và **Customers**; đối soát lại trên SSMS thấy dữ liệu ghi trực tiếp xuống ổ cứng.
   - Kiểm thử thêm **`GET /api/products/with-category`** (Eager Loading sản phẩm kèm tên nhóm hàng) và **`GET /api/products/low-stock`** (lọc các mặt hàng tồn kho thấp `<= 20` cần nhập thêm hàng).
3. **Kiểm thử tính bền vững trên WinForms Client (4 điểm):**
   - Đăng nhập trên `FormLogin`, mở **Quản lý Danh mục Kho hàng** và **Quản lý Khách hàng thành viên**, thực hiện Thêm mới / Cập nhật / Xóa.
   - **Tắt hoàn toàn cả cửa sổ WinForms lẫn Backend API**, sau đó nhấn **F5** mở lại: Toàn bộ dữ liệu vừa thay đổi vẫn được giữ nguyên vẹn từ SQL Server.
