# MiniSupermarket

Đồ án quản lý siêu thị mini gồm backend ASP.NET Core Web API và giao diện Windows Forms trên .NET 8. Hệ thống quản lý nhóm hàng, khách hàng và xác thực người dùng bằng JWT.

## Cấu trúc Solution

- `MiniSupermarket.API`: REST API, controller xác thực và nghiệp vụ, model có kiểm tra dữ liệu bằng Data Annotations. Dữ liệu nhóm hàng và khách hàng hiện lưu In-Memory.
- `MiniSupermarket.WinForms`: ứng dụng desktop gồm `FormLogin`, `FormCategoryManagement` và `FormCustomerManagement`; `ApiModels.cs` chứa các DTO, `SessionManager.cs` quản lý token và client gọi API.
- `Mini-SuperMarket-LeTruongGiang.sln`: solution gồm hai project trên.

Dữ liệu In-Memory chỉ tồn tại trong phiên chạy API và được khởi tạo lại khi API khởi động lại.

## Chức năng

### Nhóm hàng

- Xem/tải danh sách, tìm theo tên, thêm mới, cập nhật tên/mô tả và xóa sau khi xác nhận.
- Tên bắt buộc, tối đa 100 ký tự; mô tả tối đa 255 ký tự.

### Khách hàng

- Xem/tải danh sách, tìm theo tên hoặc số điện thoại, thêm mới, cập nhật và xóa.
- Tên bắt buộc, từ 2 đến 100 ký tự; số điện thoại theo mẫu `0` kèm 9 chữ số; địa chỉ tối đa 250 ký tự; điểm từ 0 đến 1.000.000.
- Số điện thoại phải duy nhất; trùng số điện thoại API trả `409 Conflict`.
- Hạng thẻ có thể chọn: Chuẩn, Bạc, Vàng, Bạch Kim. Mặc định là Chuẩn.

## JWT và phân quyền

`FormLogin` gửi thông tin đăng nhập đến `POST /api/auth/login`. `AuthController` xác thực tài khoản, phát hành JWT có thời hạn 2 giờ và trả về `{ success, token, role }`. `SessionManager` lưu token/vai trò và gắn `Authorization: Bearer <token>` cho các request từ các form quản lý.

Tài khoản dùng cho bài thực hành:

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

- Cả Admin và Cashier được truy cập CRUD/tìm kiếm nhóm hàng và khách hàng.
- `GET /api/categories/admin-dashboard` chỉ dành cho Admin.
- `GET /api/categories/staff-pos` dành cho Admin và Cashier.
- Chỉ Admin được xóa khách hàng; giao diện cũng khóa nút xóa với Cashier.
- Swagger dùng HTTP Bearer/JWT. Đăng nhập qua endpoint trên, sao chép token vào nút **Authorize**; Swagger tự thêm tiền tố Bearer.

Khóa ký JWT mẫu được cấu hình tại `MiniSupermarket.API/appsettings.json`. Với triển khai thực tế, hãy thay khóa mẫu bằng secret an toàn được quản lý ngoài mã nguồn.

## API

API HTTP mặc định: `http://localhost:5091`; Swagger UI: `http://localhost:5091/swagger`.

| Method | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `POST` | `/api/auth/login` | Công khai | Đăng nhập và nhận JWT |
| `GET` | `/api/categories` | Admin, Cashier | Danh sách nhóm hàng |
| `GET` | `/api/categories/{id}` | Admin, Cashier | Chi tiết nhóm hàng |
| `GET` | `/api/categories/search?keyword={keyword}` | Admin, Cashier | Tìm nhóm hàng |
| `POST` | `/api/categories` | Admin, Cashier | Thêm nhóm hàng |
| `PUT` | `/api/categories/{id}` | Admin, Cashier | Sửa nhóm hàng |
| `DELETE` | `/api/categories/{id}` | Admin, Cashier | Xóa nhóm hàng |
| `GET` | `/api/categories/admin-dashboard` | Admin | Endpoint dashboard |
| `GET` | `/api/categories/staff-pos` | Admin, Cashier | Endpoint POS |
| `GET` | `/api/customers` | Admin, Cashier | Danh sách khách hàng |
| `GET` | `/api/customers/{id}` | Admin, Cashier | Chi tiết khách hàng |
| `GET` | `/api/customers/search?keyword={keyword}` | Admin, Cashier | Tìm khách hàng |
| `POST` | `/api/customers` | Admin, Cashier | Thêm khách hàng |
| `PUT` | `/api/customers/{id}` | Admin, Cashier | Sửa khách hàng |
| `DELETE` | `/api/customers/{id}` | Admin | Xóa khách hàng |

## Chạy trong Visual Studio

### Yêu cầu

- Windows, Visual Studio với workload **.NET desktop development**.
- .NET 8 SDK và .NET 8 runtimes cho ASP.NET Core và Windows Desktop.

### Chạy đồng thời API và WinForms

1. Mở `Mini-SuperMarket-LeTruongGiang.sln`.
2. Nhấp phải solution, chọn **Configure Startup Projects...** / **Set Startup Projects...**.
3. Chọn **Multiple startup projects**, đặt **Start** cho `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
4. Chọn profile `http` cho API (cổng `5091`), sau đó nhấn **F5**.
5. Đăng nhập bằng một trong các tài khoản thực hành ở trên.

Có thể chạy riêng API bằng profile `http` và mở Swagger tại `http://localhost:5091/swagger`. Profile `https` dùng `https://localhost:7234` và HTTP `http://localhost:5091`. WinForms hiện gọi API qua HTTP cổng `5091`; nếu đổi cổng, cập nhật `SessionManager.ApiBaseUrl`.

## Tác giả

- **Họ tên sinh viên:** Lê Trường Giang
- **Mã sinh viên:** 2124110226
- **Lớp học phần:** CCQ2411G
