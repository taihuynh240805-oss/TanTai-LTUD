# Hệ thống Quản lý Siêu thị Mini (MiniSupermarket System)

**Bài thực hành Buổi 1 – Lập trình Ứng dụng .NET Core (.NET 8.0)**

---

## 1. Giới thiệu tổng quan

Solution **`Mini-SuperMarket-Tai`** được xây dựng theo kiến trúc phân tầng **Client – Server** chuẩn mực trên nền tảng **.NET 8.0**, bao gồm 2 project đồng bộ:

1. **`MiniSupermarket.API` (Backend – ASP.NET Core Web API):**
   - Cung cấp các RESTful API quản lý dữ liệu lưu trữ tạm trên bộ nhớ RAM (`In-Memory List`) phục vụ kiểm thử nghiệp vụ trước khi tích hợp CSDL.
   - Tích hợp sẵn giao diện **Swagger UI (`Swashbuckle.AspNetCore`)** để kiểm thử trực quan toàn bộ các điểm cuối (endpoints).
   - Bao gồm 2 phân hệ hoàn chỉnh:
     - **Quản lý Nhóm hàng (`CategoriesController`):** CRUD đầy đủ và tìm kiếm theo tên nhóm hàng.
     - **Quản lý Khách hàng thân thiết (`CustomersController`):** CRUD đầy đủ, tìm kiếm theo **Họ tên hoặc Số điện thoại**, và kiểm tra trùng số điện thoại trả về mã **`409 Conflict`**.

2. **`MiniSupermarket.WinForms` (Frontend – Windows Forms App .NET 8.0):**
   - Kết nối bất đồng bộ (`async/await`) đến Web API thông qua `HttpClient` và gói thư viện **`System.Net.Http.Json`**.
   - Cung cấp bảng điều khiển chính (`FormMain`) điều hướng đến 2 màn hình quản trị:
     - `FormCategoryManagement`: Giao diện quản lý Nhóm hàng.
     - `FormCustomerManagement`: Giao diện quản lý Khách hàng thân thiết (hạng thẻ `Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim` và điểm tích lũy).

---

## 2. Cấu trúc thư mục Solution

```text
Mini-SuperMarket-Tai/
├── Mini-SuperMarket-Tai.sln               # Tập tin Solution chính (Visual Studio 2022)
├── Mini-SuperMarket-Tai.slnLaunch         # Cấu hình chạy đồng thời cả API & WinForms
├── .gitignore                             # Loại trừ bin/, obj/, .vs/ khi đẩy lên GitHub
├── README.md                              # Tài liệu hướng dẫn cài đặt & sử dụng
│
├── MiniSupermarket.API/                   # Project Backend (ASP.NET Core Web API - .NET 8.0)
│   ├── Controllers/
│   │   ├── CategoriesController.cs        # REST API /api/categories
│   │   └── CustomersController.cs         # REST API /api/customers
│   ├── Models/
│   │   ├── Category.cs                    # Thực thể Nhóm hàng
│   │   └── Customer.cs                    # Thực thể Khách hàng thân thiết
│   ├── Properties/
│   │   └── launchSettings.json            # Cấu hình chạy tại cổng https://localhost:7123
│   └── Program.cs                         # Cấu hình Controllers & Swagger UI
│
└── MiniSupermarket.WinForms/              # Project Frontend (Windows Forms - .NET 8.0)
    ├── FormMain.cs                        # Màn hình điều hướng chính & kiểm tra kết nối API
    ├── FormCategoryManagement.cs          # Giao diện CRUD & Tìm kiếm Nhóm hàng
    ├── FormCustomerManagement.cs          # Giao diện CRUD & Tìm kiếm Khách hàng
    └── Program.cs                         # Điểm khởi chạy ứng dụng WinForms
```

---

## 3. Danh sách API Endpoints

### 3.1. Phân hệ Nhóm hàng (`/api/categories`)
| Phương thức | Đường dẫn (Endpoint) | Chức năng | Mã phản hồi |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Lấy toàn bộ danh sách nhóm hàng | `200 OK` |
| `GET` | `/api/categories/{id}` | Lấy chi tiết nhóm hàng theo ID | `200 OK` / `404 NotFound` |
| `GET` | `/api/categories/search?keyword=...` | Tìm kiếm nhóm hàng theo từ khóa tên | `200 OK` / `400 BadRequest` |
| `POST` | `/api/categories` | Thêm mới một nhóm hàng | `201 Created` / `400 BadRequest` |
| `PUT` | `/api/categories/{id}` | Cập nhật thông tin nhóm hàng | `204 NoContent` / `404 NotFound` |
| `DELETE` | `/api/categories/{id}` | Xóa nhóm hàng theo ID | `204 NoContent` / `404 NotFound` |

### 3.2. Phân hệ Khách hàng thân thiết (`/api/customers`)
| Phương thức | Đường dẫn (Endpoint) | Chức năng | Mã phản hồi |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | Lấy toàn bộ danh sách khách hàng | `200 OK` |
| `GET` | `/api/customers/{id}` | Lấy chi tiết khách hàng theo ID | `200 OK` / `404 NotFound` |
| `GET` | `/api/customers/search?keyword=...` | Tìm kiếm theo **Tên** hoặc **Số điện thoại** | `200 OK` / `400 BadRequest` |
| `POST` | `/api/customers` | Thêm mới khách hàng (kiểm tra trùng SĐT) | `201 Created` / `400` / `409 Conflict` |
| `PUT` | `/api/customers/{id}` | Cập nhật khách hàng theo ID | `204 NoContent` / `404` / `409 Conflict` |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng theo ID | `204 NoContent` / `404 NotFound` |

---

## 4. Hướng dẫn cài đặt và chạy chương trình

### Yêu cầu môi trường
- **Visual Studio 2022** (có cài workload *ASP.NET and web development* và *.NET desktop development*)
- **.NET 8.0 SDK**

### Cách 1: Chạy trên Visual Studio 2022 (Khuyên dùng)
1. Mở tệp `Mini-SuperMarket-Tai.sln` bằng **Visual Studio 2022**.
2. **Chạy riêng Backend để kiểm thử Swagger UI:**
   - Nhấp chuột phải vào `MiniSupermarket.API` -> **Set as Startup Project** -> nhấn **F5**.
   - Trình duyệt tự động mở `https://localhost:7123/swagger` để kiểm thử các API `Categories` và `Customers`.
3. **Chạy đồng thời cả Backend API và WinForms Client:**
   - Nhấp chuột phải vào Solution `Mini-SuperMarket-Tai` -> chọn **Configure Startup Projects...**.
   - Chọn **Multiple startup projects**, đặt Action của cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start** -> nhấn **OK** (hoặc chọn sẵn cấu hình `"Chạy đồng thời API & WinForms"` từ thanh công cụ).
   - Nhấn **F5** để khởi chạy đồng thời Server và giao diện WinForms.

### Cách 2: Chạy bằng dòng lệnh (.NET CLI)
Mở 2 cửa sổ Terminal tại thư mục `Mini-SuperMarket-Tai`:

- **Terminal 1 (Chạy Backend API tại cổng `7123`):**
  ```powershell
  dotnet run --project MiniSupermarket.API --launch-profile https
  ```
- **Terminal 2 (Chạy ứng dụng WinForms):**
  ```powershell
  dotnet run --project MiniSupermarket.WinForms
  ```

---

## 5. Kịch bản nghiệm thu

1. **Swagger UI:** Truy cập `https://localhost:7123/swagger`, thực thi `GET`, `GET /search`, `POST`, `PUT`, `DELETE` cho cả **Categories** và **Customers**. Thử `POST /api/customers` với số điện thoại đã tồn tại (`0901122334`) để kiểm tra phản hồi **`409 Conflict`**.
2. **WinForms – Quản lý Nhóm hàng:** Mở phân hệ số 1 từ màn hình chính, kiểm tra tự động tải danh sách, chọn dòng đổ lên ô nhập, Thêm mới, Cập nhật, Xóa và Tìm kiếm theo từ khóa.
3. **WinForms – Quản lý Khách hàng:** Mở phân hệ số 2, thực hiện Thêm/Sửa/Xóa khách hàng với `ComboBox` hạng thẻ, tìm kiếm theo Tên hoặc SĐT, và thử thêm trùng số điện thoại để xác nhận cảnh báo lỗi từ Server.
