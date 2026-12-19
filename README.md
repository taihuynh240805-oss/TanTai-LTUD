# Giải pháp Quản lý Kho và Thanh toán Điện tử cho Cửa hàng Mini — Bách hóa Mini Hồng Phát

* **Học phần:** Lập trình Ứng dụng .NET Core (.NET 8.0)
* **Sinh viên thực hiện:** Huỳnh Tấn Tài — **MSSV:** `2124110167` — **Lớp:** `CCQ2411E` (STT: 62)
* **Phiên bản hiện tại (`buoi-4`):** Thiết kế **Kiến trúc Giao diện Đơn khung `FormMainShell` (Sidebar & Main Workspace)**, nhúng động **6 Form nghiệp vụ** và **Phân quyền RBAC 2 lớp (`Admin` / `Cashier` / `Warehouse`)** đồng bộ **SQL Server & EF Core 8.0**.

---

## 1. Kiến trúc Single-Form Shell & 6 Phân hệ Nghiệp vụ (Buổi 4)

Toàn bộ giao diện WinForms Client (`MiniSupermarket.WinForms`) được nâng cấp lên kiến trúc đơn khung chuẩn doanh nghiệp **`FormMainShell` (`1280 x 720`)**:

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│                          FormMainShell (1280 x 720)                          │
├──────────────────────┬───────────────────────────────────────────────────────┤
│ panelSidebar (240px) │ panelTopHeader (Tên phân hệ & Nhân viên / Vai trò)    │
│ 🛒 HỒNG PHÁT POS     ├───────────────────────────────────────────────────────┤
│ - btnPOS             │                                                       │
│ - btnCategory        │ panelMainContent (Dock = Fill)                        │
│ - btnProduct         │ Nhúng động (TopLevel = false, FormBorderStyle = None) │
│ - btnCustomer        │   1. FormPOS (Quét Barcode, Giỏ hàng, Thanh toán F9)  │
│ - btnReports         │   2. FormCategoryManagement (Danh mục nhóm hàng)      │
│ - btnUserManage      │   3. FormProductManagement (Sản phẩm & Tồn kho)       │
│ ──────────────────── │   4. FormCustomerManagement (Khách hàng & Tích điểm)  │
│ 🚪 btnLogout         │   5. FormQuickReport (3 thẻ KPI Doanh thu theo ngày)  │
│                      │   6. FormUserManagement (Tài khoản & Khóa/Reset MK)   │
└──────────────────────┴───────────────────────────────────────────────────────┘
```

---

## 2. Bảng Phân quyền Truy cập theo Vai trò (RBAC – 2 Lớp Bảo vệ)

Hệ thống áp dụng **phân quyền đa tầng (Defense-in-Depth)**:
1. **Ẩn/Hiện trực tiếp trên Sidebar (`ApplyRolePermissions`)** và tự động mở màn hình chuyên môn mặc định (`OpenDefaultScreenByRole`).
2. **Chặn logic cấp sự kiện bấm nút (`Action-Level Guard`)** ngay trên WinForms + **`[Authorize(Roles = "...")]`** trên Backend Web API.

| Vai trò (`Role`) | Tài khoản kiểm thử (MK: `123456`) | Màn hình mở mặc định | Các phân hệ được cấp phép | Chức năng bị ngăn chặn tuyệt đối |
| :--- | :--- | :--- | :--- | :--- |
| **`Admin`** | `admin01`, `admin02`, `supervisor` | `FormCategoryManagement` | **Toàn quyền cả 6 phân hệ**: Xem / Thêm / Sửa / Xóa toàn bộ Danh mục, Sản phẩm, Khách hàng, Bán hàng POS, Báo cáo KPI, Quản trị Tài khoản | Không bị chặn (Toàn quyền hệ thống) |
| **`Cashier`** *(Thu ngân)* | `cashier01` -> `cashier06` | **`FormPOS`** | Bán hàng tại quầy POS + **Chỉ được Xem / Tra cứu (Read-Only)** Danh mục, Sản phẩm tồn kho và Khách hàng *(khóa toàn bộ nút Thêm / Sửa / Xóa)* | Cấm Thêm/Sửa/Xóa dữ liệu danh mục/kho/khách hàng, Báo cáo doanh thu, Quản trị tài khoản |
| **`Warehouse`** *(Thủ kho)* | `ware01` -> `ware05` | **`FormProductManagement`** | Quản lý nhập/cập nhật Sản phẩm tồn kho & Xem Danh mục *(khóa nút Xóa)* | Bán hàng POS, Quản lý khách hàng, Báo cáo doanh thu, Quản trị tài khoản |

---

## 3. Các API Backend hoàn chỉnh trên `MiniSupermarket.API`

* **`AuthController` (`/api/auth/login`):** Xác thực từ bảng `dbo.Users` trên SQL Server, kiểm tra trạng thái khóa `IsActive`, cấp JWT Token (`HS256`).
* **`CategoriesController` (`/api/categories`):** CRUD & Tìm kiếm nhóm hàng trên SQL Server (`Admin`, `Warehouse` thêm/sửa/xóa; kiểm tra khóa ngoại tồn kho).
* **`ProductsController` (`/api/products`):**
  * `GET /api/products?categoryId=...&keyword=...`: Lọc kết hợp nhóm hàng & mã vạch/tên sản phẩm (Eager Loading `.Include(p => p.Category)`).
  * `GET /api/products/barcode/{barcode}`: Tra cứu nhanh mặt hàng khi quét mã vạch tại quầy POS.
  * `GET /api/products/low-stock`: Cảnh báo mặt hàng sắp hết tồn kho (`StockQuantity <= 20`).
  * `POST`, `PUT /{id}`, `DELETE /{id}`: Quản lý kho hàng dành cho `Admin` & `Warehouse`.
* **`CustomersController` (`/api/customers`):** CRUD & Tra cứu khách hàng thành viên theo Tên/SĐT (`Admin`, `Cashier`; chỉ `Admin` được xóa).
* **`OrdersController` (`/api/orders`):**
  * `POST /api/orders/checkout`: Giao dịch thanh toán hóa đơn POS (`Transaction`), **tự động trừ `StockQuantity` trong kho** và **cộng điểm thưởng / nâng hạng thẻ** cho khách thành viên.
  * `GET /api/orders/quick-report?date=yyyy-MM-dd`: Thống kê 3 chỉ số KPI (**Tổng số hóa đơn**, **Tổng doanh thu**, **Mặt hàng bán chạy nhất**) + danh sách hóa đơn trong ngày (chỉ `Admin`).
* **`UsersController` (`/api/users`):** Xem danh sách nhân viên, tạo tài khoản mới, đặt lại mật khẩu (`/reset-password`) và Khóa/Mở khóa tài khoản (`/toggle-lock`) dành riêng cho `Admin`.

---

## 4. Hướng dẫn Chạy & Kịch bản Nghiệm thu Buổi 4 (10 điểm)

### Khởi chạy nhanh trên máy phòng thực hành
```powershell
cd $HOME\Desktop
dotnet nuget locals all --clear
git clone -b buoi-4 https://github.com/taihuynh240805-oss/TanTai-LTUD.git
```
1. Mở `Mini-SuperMarket-Tai.sln` bằng **Visual Studio 2022** (chỉnh `DefaultConnection` trong `appsettings.json` sang `User Id=sa;Password=123456` nếu máy trường dùng `sa`).
2. Chạy `dotnet restore --source https://api.nuget.org/v3/index.json` trong *Developer PowerShell* (nếu cần), chọn **"Chạy đồng thời API & WinForms"** rồi nhấn **F5**.

### Kịch bản kiểm thử 4 mốc giao diện (8 điểm + 2 điểm GitHub)
1. **Đăng nhập Thu ngân (`cashier01` / `123456`):**
   - Vào thẳng **`FormPOS`**, Sidebar chỉ hiện **2 nút** (`Bán hàng POS`, `Quản lý Khách hàng`).
   - Nhập mã vạch `893456789001` nhấn `Enter` -> Nhập SĐT `0901122334` bấm `Tra cứu` -> Nhập tiền khách đưa `50000` -> Nhấn **`THANH TOÁN (F9)`** -> Hóa đơn lưu vào SQL Server và trừ tồn kho!
2. **Bấm `🚪 Đăng xuất phiên` -> Đăng nhập Thủ kho (`ware01` / `123456`):**
   - Vào thẳng **`FormProductManagement`**, Sidebar chỉ hiện **2 nút** (`Quản lý Danh mục`, `Quản lý Sản phẩm`).
   - Kiểm tra lọc sản phẩm theo `ComboBox` Nhóm hàng, thêm/cập nhật số lượng tồn kho sản phẩm.
3. **Bấm `🚪 Đăng xuất phiên` -> Đăng nhập Quản trị viên (`admin01` / `123456`):**
   - Sidebar mở đầy đủ **6 nút chức năng**.
   - Bấm **`📊 Báo cáo Doanh thu` (`FormQuickReport`)**: Xem ngay 3 thẻ KPI đơn hàng vừa thanh toán ở bước 1 (hoặc bấm nút `Xem ngày mẫu 01/10/2026`).
   - Bấm **`🛡 Quản trị Tài khoản` (`FormUserManagement`)**: Tạo nhân viên mới, đặt lại mật khẩu hoặc Khóa/Mở khóa tài khoản trực tiếp trên SQL Server.
