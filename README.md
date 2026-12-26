# Giải pháp Quản lý Kho và Thanh toán Điện tử cho Cửa hàng Mini — Bách hóa Mini Hồng Phát

* **Học phần:** Lập trình Ứng dụng .NET Core (.NET 8.0)
* **Sinh viên thực hiện:** Huỳnh Tấn Tài — **MSSV:** `2124110167` — **Lớp:** `CCQ2411E` (STT: 62)
* **Phiên bản hiện tại (`buoi-5`):** Hoàn thiện toàn diện **ADO.NET Nâng cao (`Microsoft.Data.SqlClient`), Stored Procedure (`sp_GetRevenueByCashier`, `sp_GetTop5SellingProducts`) & Giao dịch Thanh toán / Hủy đơn POS Đa bảng bằng `SqlTransaction` chuẩn ACID**, kết nối đồng bộ lên **WinForms Shell (`FormPOS` & `FormQuickReport`)** và Project Console riêng **`Lab05_Tiet1_AdoNet`**.

---

## 1. Cấu trúc 3 Project trong Solution (`buoi-5`)

```text
Mini-SuperMarket-Tai/
├── Mini-SuperMarket-Tai.sln
├── Mini-SuperMarket-Tai.slnLaunch             # Cấu hình chạy đồng thời API & WinForms
├── Lab05_Tiet1_AdoNet/                        # [Buổi 5 - Tiết 1 & Tiết 4] Project Console độc lập
│   ├── Program.cs                             # Menu điều hướng 4 bài thực hành ADO.NET thuần
│   └── Exercises/
│       ├── Bai1_DemSanPham_Scalar.cs          # ExecuteScalar() đếm tổng mặt hàng
│       ├── Bai2_CapNhatTonKho_NonQuery.cs     # ExecuteNonQuery() + SqlParameter chống SQL Injection
│       ├── Bai3_DocDanhSach_DataReader.cs     # SqlDataReader (Connected Mode - Forward-Only)
│       └── Bai4_MoPhongTransaction_Rollback.cs# Mô phỏng BeginTransaction & Rollback bảo toàn tồn kho
│
├── MiniSupermarket.API/                       # Project Backend Web API (.NET 8.0)
│   ├── Scripts/
│   │   └── Lab05_StoredProcedures.sql         # [Buổi 5 - Tiết 3] Script 3 Stored Procedures chuẩn T-SQL
│   ├── Controllers/
│   │   ├── AdoProductController.cs            # [Tiết 2] Tra cứu Barcode SqlDataReader & DataTable Cache
│   │   ├── ReportsController.cs               # [Tiết 3] Gọi Stored Procedures xuất báo cáo doanh thu
│   │   ├── CheckoutController.cs              # [Tiết 5] POST /api/checkout & DELETE /cancel/{id} (SqlTransaction ACID)
│   │   ├── AuthController.cs                  # Xác thực JWT từ bảng Users
│   │   ├── CategoriesController.cs            # Quản lý danh mục kho (EF Core)
│   │   ├── ProductsController.cs              # Quản lý sản phẩm & tồn kho (EF Core)
│   │   ├── CustomersController.cs             # Quản lý khách hàng thành viên (địa chỉ 2 cấp TP.HCM mới)
│   │   └── UsersController.cs                 # Quản trị tài khoản & phân quyền RBAC
│   └── Program.cs                             # Tự động Migrate CSDL + Tự động tạo sẵn 3 Stored Procedures
│
└── MiniSupermarket.WinForms/                  # Project Frontend WinForms Single-Form Shell (.NET 8.0)
    ├── FormMainShell.cs                       # Khung Sidebar & MainWorkspace phân quyền 3 vai trò
    ├── FormPOS.cs                             # Quét Barcode qua AdoProductController & Thanh toán qua CheckoutController
    ├── FormQuickReport.cs                     # Xem KPI ngày, gọi SP Doanh thu Thu ngân, Top 5 SP & Hủy đơn hoàn kho
    ├── FormProductManagement.cs               # Quản lý kho hàng
    ├── FormCategoryManagement.cs              # Quản lý nhóm hàng
    ├── FormCustomerManagement.cs              # Quản lý khách hàng
    └── FormUserManagement.cs                  # Quản trị nhân viên
```

---

## 2. Danh sách các API ADO.NET & Stored Procedure mới của Buổi 5

### 2.1. Tiết 2 – `AdoProductController` (`/api/ado-products`)
| Phương thức | Endpoint | Kỹ thuật ADO.NET | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/ado-products/barcode/{barcode}` | `SqlDataReader` (*Connected*) | Tra cứu mã vạch siêu tốc < 100ms cho súng quét POS |
| `GET` | `/api/ado-products/disconnected-cache` | `SqlDataAdapter` + `DataTable` | Nạp danh sách sản phẩm lưu đệm trên RAM (*Disconnected*) |
| `GET` | `/api/ado-products/filter-stock?minStock=50` | `SqlDataReader` + `SqlParameter` | *(Bài 2.1)* Lọc mặt hàng sắp hết tồn kho |
| `GET` | `/api/ado-products/count-by-category` | `DataTable` + `GROUP BY` | *(Bài 2.2)* Đếm số lượng sản phẩm theo từng nhóm hàng |

### 2.2. Tiết 3 – `ReportsController` (`/api/reports`) & Stored Procedures
*(Cả 3 Stored Procedure được tự động khởi tạo vào SQL Server ngay khi chạy `MiniSupermarket.API`)*
| Phương thức | Endpoint | Stored Procedure gọi tới | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/reports/revenue-by-cashier` | `sp_GetRevenueByCashier` | Tổng hợp số đơn, doanh thu, điểm thưởng theo từng thu ngân |
| `GET` | `/api/reports/revenue-by-date-range` | `sp_GetRevenueByDateRange` | *(Bài 3.1)* Báo cáo doanh thu thu ngân theo khoảng ngày `@FromDate` – `@ToDate` |
| `GET` | `/api/reports/top5-selling-products` | `sp_GetTop5SellingProducts` | *(Bài 3.2)* Top 5 sản phẩm có số lượng bán chạy nhất |

### 2.3. Tiết 5 – `CheckoutController` (`/api/checkout`) & Chuẩn ACID `SqlTransaction`
| Phương thức | Endpoint | Chuỗi xử lý `SqlTransaction` | Mô tả |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/checkout` | `INSERT Orders (OUTPUT INSERTED.OrderId)` -> Kiểm tra kho -> `INSERT OrderDetails` -> `UPDATE Products` -> `UPDATE Customers` -> **`Commit()`** / **`Rollback()`** | Thanh toán giỏ hàng POS; tự động Rollback sạch 100% nếu bất kỳ sản phẩm nào vượt tồn kho |
| `DELETE` | `/api/checkout/cancel/{orderId}` | Đọc đơn -> Cộng hoàn trả kho `Products` -> Trừ lại điểm `Customers` -> Xóa `OrderDetails` -> Xóa `Orders` -> **`Commit()`** | *(Bài mở rộng Tiết 5)* Hủy hóa đơn bán lẻ và khôi phục nguyên trạng tồn kho |

---

## 3. Hướng dẫn Chạy & Kịch bản Kiểm thử 7 Tiêu chí Rubric Buổi 5

### Khởi chạy nhanh trên máy phòng thực hành
```powershell
cd $HOME\Desktop
Remove-Item -Recurse -Force .\TanTai-LTUD -ErrorAction SilentlyContinue
dotnet nuget locals all --clear
Set-Content -Path "$env:APPDATA\NuGet\NuGet.Config" -Value '<?xml version="1.0" encoding="utf-8"?><configuration><packageSources><add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" /></packageSources></configuration>' -Encoding UTF8
git clone -b buoi-5 https://github.com/taihuynh240805-oss/TanTai-LTUD.git
cd .\TanTai-LTUD
dotnet restore --source https://api.nuget.org/v3/index.json
```
*(Mở `Mini-SuperMarket-Tai.sln`, chỉnh `DefaultConnection` trong `MiniSupermarket.API/appsettings.json` sang `User Id=sa;Password=123456` nếu máy trường dùng `sa`).*

### Kiểm thử từng phần theo Rubric:
1. **Chạy Project Console riêng (Tiết 1 & Tiết 4):**
   - Trong *Solution Explorer*, chuột phải vào **`Lab05_Tiet1_AdoNet` -> `Set as Startup Project` -> nhấn `F5`** (hoặc gõ `dotnet run --project Lab05_Tiet1_AdoNet`).
   - Bấm phím `1`, `2`, `3` để kiểm chứng `ExecuteScalar`, `ExecuteNonQuery`, `SqlDataReader` và phím `4` để xem mô phỏng `SqlTransaction.Rollback()` bảo toàn tồn kho SP 1.
2. **Kiểm thử trên Swagger UI (`https://localhost:7123/swagger`):**
   - **Tiết 2:** Gọi `GET /api/ado-products/barcode/893456789001` (`200 OK`) & mã sai `999999999999` (`404 Not Found`); gọi `GET /api/ado-products/disconnected-cache`.
   - **Tiết 3:** Gọi `GET /api/reports/revenue-by-cashier` xuất báo cáo từ `sp_GetRevenueByCashier`.
   - **Tiết 5 – Commit (`200 OK`):** Gọi `POST /api/checkout` mua 2 gói Snack (ID `1`) và 3 lon Coca (ID `5`).
   - **Tiết 5 – Rollback (`400 BadRequest`):** Gọi `POST /api/checkout` đặt `quantity: 999` cho hộp bánh Danisa (ID `2`) -> Hệ thống báo *"Giao dịch thanh toán bị hủy và đã được Rollback an toàn!"*, kiểm tra SSMS không sinh đơn rác.
   - **Mở rộng Tiết 5:** Gọi `DELETE /api/checkout/cancel/{orderId}` để hủy đơn vừa tạo và cộng hoàn trả lại tồn kho.
3. **Kiểm thử trực tiếp trên WinForms (`Chạy đồng thời API & WinForms`):**
   - Trên **`FormPOS`**: Quét mã `893456789002`, sửa cột vàng `SL` thành `999` rồi nhấn **`THANH TOÁN (F9)`** để xem hộp thoại **SqlTransaction Rollback** bật lên trực quan; sửa lại `SL = 1` để thanh toán thành công!
   - Đăng nhập `admin01 / 123456` vào **`📊 Báo cáo Doanh thu` (`FormQuickReport`)**: Bấm **`👤 Doanh thu Thu ngân (SP)`**, **`🏆 Top 5 Bán chạy (SP)`**, hoặc chọn 1 hóa đơn bấm **`↩ Hủy đơn & Hoàn kho`**.
