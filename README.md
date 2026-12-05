# Hệ thống Quản lý Siêu thị Mini (MiniSupermarket System)

**Lập trình Ứng dụng .NET Core (.NET 8.0) – Thực hành Buổi 1 & Buổi 2**

---

## 1. Giới thiệu tổng quan

Solution **`Mini-SuperMarket-Tai`** được xây dựng theo kiến trúc phân tầng **Client – Server** chuẩn doanh nghiệp trên nền tảng **.NET 8.0**, bao gồm 2 project đồng bộ:

1. **`MiniSupermarket.API` (Backend – ASP.NET Core Web API):**
   - **Buổi 1:** Cung cấp các RESTful API quản lý dữ liệu In-Memory cho 2 phân hệ **Nhóm hàng (`Categories`)** và **Khách hàng thân thiết (`Customers`)**, tích hợp giao diện kiểm thử **Swagger UI (`Swashbuckle.AspNetCore`)**.
   - **Buổi 2 (Bảo mật JWT, Phân quyền & Validation):**
     - Tích hợp **`AuthController`** cấp phát **JWT Token (`HS256`, thời hạn 2 giờ)** theo cơ chế xác thực không trạng thái (*Stateless Authentication*).
     - Cấu hình `JwtBearer` Middleware (`UseAuthentication()` -> `UseAuthorization()`) và nút **Authorize (ổ khóa)** ngay trên Swagger UI.
     - Bảo vệ API bằng `[Authorize]` và phân quyền chi tiết theo vai trò (`Admin` vs `Cashier`).
     - Ràng buộc dữ liệu đầu vào tự động bằng **`Data Annotations`** (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`), tự động trả mã `400 BadRequest` khi dữ liệu không hợp lệ.

2. **`MiniSupermarket.WinForms` (Frontend – Windows Forms App .NET 8.0):**
   - **Buổi 1:** Kết nối bất đồng bộ (`async/await`) qua `HttpClient` + `System.Net.Http.Json` hiển thị và thao tác CRUD trên `DataGridView`.
   - **Buổi 2:**
     - Bổ sung màn hình đăng nhập **`FormLogin`** làm màn hình khởi chạy đầu tiên.
     - Quản lý phiên làm việc tập trung qua **`SessionManager`** (lưu trữ `JwtToken`, `CurrentRole`, `CurrentUsername`) và dịch vụ **`ApiClientService`**.
     - Tự động đính kèm Header `Authorization: Bearer <token>` trong mọi yêu cầu gọi API.
     - **Phân quyền trực tiếp trên giao diện (UI Authorization):** Khóa chức năng xóa khách hàng (`Xóa (Chỉ Admin)`) khi đăng nhập bằng quyền Thu ngân (`Cashier`) và hỗ trợ **Đăng xuất / Đổi tài khoản** ngay trên bảng điều khiển chính `FormMain`.

---

## 2. Tài khoản đăng nhập thử nghiệm (Buổi 2)

| Tài khoản (`Username`) | Mật khẩu (`Password`) | Vai trò (`Role`) | Quyền hạn trong hệ thống |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | **`Admin`** | Toàn quyền quản trị hệ thống, truy cập `/admin-dashboard`, `/staff-pos`, Xem/Thêm/Sửa/**Xóa** Nhóm hàng và Khách hàng. |
| `cashier` | `123456` | **`Cashier`** | Quyền nhân viên thu ngân: truy cập `/staff-pos` (bị chặn `403` tại `/admin-dashboard`), Xem/Tìm kiếm/Thêm/Sửa Khách hàng (**không có quyền Xóa** khách hàng). |

---

## 3. Cấu trúc thư mục Solution

```text
Mini-SuperMarket-Tai/
├── Mini-SuperMarket-Tai.sln               # Tập tin Solution chính (Visual Studio 2022)
├── Mini-SuperMarket-Tai.slnLaunch         # Cấu hình chạy đồng thời cả API & WinForms
├── .gitignore                             # Loại trừ bin/, obj/, .vs/ khi đẩy lên GitHub
├── README.md                              # Tài liệu hướng dẫn cài đặt, bảo mật JWT & nghiệm thu
│
├── MiniSupermarket.API/                   # Project Backend (ASP.NET Core Web API - .NET 8.0)
│   ├── Controllers/
│   │   ├── AuthController.cs              # [Buổi 2] Cấp phát JWT Token (POST /api/auth/login)
│   │   ├── CategoriesController.cs        # REST API /api/categories + [Authorize] + Role Endpoints
│   │   └── CustomersController.cs         # REST API /api/customers + Phân quyền Xóa cho Admin
│   ├── Models/
│   │   ├── Category.cs                    # Thực thể Nhóm hàng + Data Annotations
│   │   └── Customer.cs                    # Thực thể Khách hàng + Data Annotations (Regex SĐT, Range)
│   ├── Properties/
│   │   └── launchSettings.json            # Cấu hình chạy tại cổng https://localhost:7123
│   ├── appsettings.json                   # Lưu khóa bí mật JwtSettings:Secret
│   └── Program.cs                         # Cấu hình JwtBearer, Middleware & Swagger Authorize
│
└── MiniSupermarket.WinForms/              # Project Frontend (Windows Forms - .NET 8.0)
    ├── SessionManager.cs                  # [Buổi 2] Lưu trữ JwtToken, CurrentRole & ApiClientService
    ├── FormLogin.cs                       # [Buổi 2] Màn hình Đăng nhập hệ thống
    ├── FormMain.cs                        # Bảng điều khiển chính, kiểm tra Role API & Đăng xuất
    ├── FormCategoryManagement.cs          # Giao diện CRUD Nhóm hàng đính kèm Bearer Token
    ├── FormCustomerManagement.cs          # Giao diện CRUD Khách hàng + Phân quyền khóa nút Xóa
    └── Program.cs                         # Khởi chạy FormLogin đầu tiên
```

---

## 4. Danh sách API Endpoints & Phân quyền

### 4.1. Phân hệ Xác thực (`/api/auth`)
| Phương thức | Đường dẫn (Endpoint) | Quyền yêu cầu | Chức năng | Mã phản hồi |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Công khai | Xác thực tài khoản & cấp phát JWT Token | `200 OK` / `401 Unauthorized` |

### 4.2. Phân hệ Nhóm hàng (`/api/categories`)
| Phương thức | Đường dẫn (Endpoint) | Quyền yêu cầu | Chức năng | Mã phản hồi |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Đã đăng nhập | Lấy toàn bộ danh sách nhóm hàng | `200 OK` / `401` |
| `GET` | `/api/categories/{id}` | Đã đăng nhập | Lấy chi tiết nhóm hàng theo ID | `200 OK` / `401` / `404` |
| `GET` | `/api/categories/search?keyword=...` | Đã đăng nhập | Tìm kiếm nhóm hàng theo tên | `200 OK` / `400` / `401` |
| `POST` | `/api/categories` | Đã đăng nhập | Thêm mới nhóm hàng | `201 Created` / `400` / `401` |
| `PUT` | `/api/categories/{id}` | Đã đăng nhập | Cập nhật nhóm hàng | `204 NoContent` / `401` / `404` |
| `DELETE` | `/api/categories/{id}` | Đã đăng nhập | Xóa nhóm hàng theo ID | `204 NoContent` / `401` / `404` |
| `GET` | `/api/categories/admin-dashboard` | **`Admin`** | Kiểm tra vùng quản trị hệ thống | `200 OK` / `401` / **`403 Forbidden`** |
| `GET` | `/api/categories/staff-pos` | `Admin`, `Cashier` | Kiểm tra màn hình bán hàng POS | `200 OK` / `401` |

### 4.3. Phân hệ Khách hàng thân thiết (`/api/customers`)
| Phương thức | Đường dẫn (Endpoint) | Quyền yêu cầu | Chức năng | Mã phản hồi |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin`, `Cashier` | Lấy toàn bộ danh sách khách hàng | `200 OK` / `401` |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Lấy chi tiết khách hàng theo ID | `200 OK` / `401` / `404` |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Tìm theo **Tên** hoặc **Số điện thoại** | `200 OK` / `400` / `401` |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Thêm khách hàng (Validate SĐT 10 số, điểm >= 0, chống trùng SĐT) | `201 Created` / `400` / `409` |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Cập nhật thông tin khách hàng | `204 NoContent` / `400` / `404` / `409` |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Xóa khách hàng (Thu ngân bị chặn) | `204 NoContent` / **`403 Forbidden`** / `404` |

---

## 5. Hướng dẫn cài đặt và chạy chương trình

1. Mở tệp `Mini-SuperMarket-Tai.sln` bằng **Visual Studio 2022** (có cài *.NET 8.0 SDK*).
2. Chọn cấu hình khởi chạy **"Chạy đồng thời API & WinForms"** (hoặc vào *Configure Startup Projects -> Multiple startup projects -> đặt cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành `Start`*).
3. Nhấn **F5**:
   - Trình duyệt mở giao diện **Swagger UI** tại `https://localhost:7123/swagger` (đã tích hợp sẵn nút **Authorize** hình ổ khóa ở góc phải trên cùng).
   - Ứng dụng WinForms bật màn hình **`FormLogin`**.

---

## 6. Kịch bản nghiệm thu Buổi 2

1. **Trên Swagger UI (`https://localhost:7123/swagger`):**
   - Gọi `GET /api/categories` hoặc `GET /api/customers` khi chưa nhập Token -> Nhận **`401 Unauthorized`**.
   - Gọi `POST /api/auth/login` với `cashier` / `123456` -> Copy chuỗi `token`, bấm nút **Authorize (ổ khóa)** và dán `Bearer <token>`.
   - Gọi `GET /api/categories/staff-pos` -> Nhận **`200 OK`**; gọi `GET /api/categories/admin-dashboard` -> Nhận **`403 Forbidden`**.
   - Gọi `POST /api/customers` với SĐT sai (`"12345"`) hoặc `RewardPoints = -10` -> Nhận **`400 BadRequest`** từ `Data Annotations`.
   - Gọi `DELETE /api/customers/1` bằng quyền `Cashier` -> Nhận **`403 Forbidden`**. Đăng nhập lại bằng `admin` / `123456` -> Xóa thành công (**`204 NoContent`**).
2. **Trên giao diện WinForms (`MiniSupermarket.WinForms`):**
   - Đăng nhập bằng `cashier` / `123456` -> Mở `FormCustomerManagement` xác nhận nút Xóa bị khóa (`Xóa (Chỉ Admin)`), vẫn Xem/Thêm/Sửa/Tìm kiếm bình thường.
   - Bấm **Đăng xuất / Đổi TK** trên màn hình chính, đăng nhập lại bằng `admin` / `123456` -> Xác nhận có đầy đủ quyền Thêm, Sửa, Xóa trên toàn hệ thống.
