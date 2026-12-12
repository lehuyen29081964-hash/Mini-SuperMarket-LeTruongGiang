# MiniSupermarket

Đồ án quản lý siêu thị mini, gồm **Backend ASP.NET Core Web API** và **Frontend Windows Forms**. Ứng dụng minh họa các thao tác quản lý danh mục và khách hàng thông qua REST API.

## Tổng quan

| Thành phần | Công nghệ | Mô tả |
|---|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API, .NET 8 | Cung cấp REST API cho danh mục và khách hàng. Dữ liệu hiện được lưu **In-Memory** trong RAM. |
| `MiniSupermarket.WinForms` | Windows Forms, .NET 8 | Giao diện desktop có màn hình chính và các form quản lý danh mục, khách hàng. |

> **Lưu ý về dữ liệu:** Vì API sử dụng In-Memory, thay đổi dữ liệu chỉ tồn tại trong phiên chạy hiện tại và sẽ mất khi khởi động lại API.

## Chức năng

### Danh mục (Categories)

- Tải và hiển thị danh sách danh mục.
- Tìm kiếm danh mục theo tên.
- Thêm danh mục mới.
- Chỉnh sửa tên và mô tả danh mục đã chọn.
- Xóa danh mục đã chọn sau khi xác nhận.
- Chọn một dòng trong bảng để đưa thông tin lên các trường nhập liệu.

### Khách hàng (Customers)

- Tải và hiển thị danh sách khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Thêm khách hàng mới.
- Chỉnh sửa tên, số điện thoại, địa chỉ và điểm thưởng.
- Xóa khách hàng đã chọn sau khi xác nhận.
- Chọn một dòng trong bảng để đưa thông tin lên các trường nhập liệu.
- API tự tính hạng thành viên theo điểm thưởng: Kim cương (từ 1.000), Vàng (từ 500), Bạc (từ 100), Thành viên (dưới 100).

## API endpoints

Địa chỉ gốc khi chạy profile HTTP:

```text
http://localhost:5091/api
```

### Categories

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/categories` | Lấy toàn bộ danh mục |
| `GET` | `/api/categories/{id}` | Lấy danh mục theo ID |
| `GET` | `/api/categories/search?keyword={keyword}` | Tìm danh mục theo tên |
| `POST` | `/api/categories` | Thêm danh mục |
| `PUT` | `/api/categories/{id}` | Cập nhật danh mục |
| `DELETE` | `/api/categories/{id}` | Xóa danh mục |

Ví dụ dữ liệu gửi khi thêm/cập nhật:

```json
{
  "categoryName": "Đồ uống",
  "description": "Nước giải khát và nước đóng chai"
}
```

### Customers

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/customers` | Lấy toàn bộ khách hàng |
| `GET` | `/api/customers/{id}` | Lấy khách hàng theo ID |
| `GET` | `/api/customers/search?keyword={keyword}` | Tìm theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | Thêm khách hàng |
| `PUT` | `/api/customers/{id}` | Cập nhật khách hàng |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng |

Ví dụ dữ liệu gửi khi thêm/cập nhật:

```json
{
  "customerName": "Nguyễn Văn An",
  "phoneNumber": "0901234567",
  "address": "Quận 1, TP.HCM",
  "rewardPoints": 1200
}
```

Hạng thành viên được API tính tự động dựa trên `rewardPoints`; số điện thoại khách hàng phải là duy nhất.

## Cấu hình và chạy trong Visual Studio

### Yêu cầu

- Windows và Visual Studio có workload **.NET desktop development**.
- .NET 8 SDK.

### Chạy đồng thời API và WinForms

1. Mở `Mini-SuperMarket-LeTruongGiang.sln` trong Visual Studio.
2. Trong **Solution Explorer**, nhấp phải solution và chọn **Configure Startup Projects...** (hoặc **Set Startup Projects...**, tùy phiên bản Visual Studio).
3. Chọn **Multiple startup projects**.
4. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
5. Với `MiniSupermarket.API`, chọn launch profile **http**. Profile này chạy API tại `http://localhost:5091`.
6. Nhấn **F5** để chạy đồng thời; API khởi động cùng ứng dụng WinForms.

Solution cũng có cấu hình khởi chạy Visual Studio tại `Mini-SuperMarket-LeTruongGiang.slnLaunch` với tên **MiniSupermarket API + WinForms**. Nếu phiên bản Visual Studio nhận cấu hình này, có thể chọn cấu hình đó thay cho việc thiết lập thủ công ở trên.

WinForms gọi API tại `http://localhost:5091/api/`, nên cần đảm bảo API dùng profile HTTP trên đúng cổng `5091`. Nếu đổi cổng API, cập nhật `BaseAddress` trong `MiniSupermarket.WinForms/ApiClient.cs` cho khớp.

### Chạy riêng từng project

- Chạy API: đặt `MiniSupermarket.API` làm startup project và chọn profile **http**.
- Chạy giao diện: đặt `MiniSupermarket.WinForms` làm startup project; API phải đang chạy ở cổng `5091` để các chức năng dữ liệu hoạt động.

## Swagger và kiểm tra nhanh

Khi API chạy ở môi trường Development, Swagger UI có tại:

```text
http://localhost:5091/swagger
```

Có thể kiểm tra nhanh một endpoint bằng trình duyệt:

```text
http://localhost:5091/api/categories
```

## Cấu trúc solution

```text
.
├── MiniSupermarket.API/
│   ├── Controllers/
│   ├── Models/
│   └── Properties/launchSettings.json
├── MiniSupermarket.WinForms/
│   ├── Form1.cs
│   ├── FormCustomerManagement.cs
│   ├── FormCategoryManagement.cs
│   └── ApiClient.cs
├── Mini-SuperMarket-LeTruongGiang.sln
└── README.md
```

## 5. Tác giả

- **Họ tên sinh viên:** Lê Trường Giang
- **Mã sinh viên:** 2124110226
- **Lớp học phần:** CCQ2411G
