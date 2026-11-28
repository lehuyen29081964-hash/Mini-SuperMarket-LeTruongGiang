# Hệ Thống Quản Lý Siêu Thị Mini (MiniSupermarket System)

- **Sinh viên thực hiện:** Lê Trường Giang
- **Nội dung:** Thực hành Buổi 1 - Lập trình Ứng dụng .NET Core (ASP.NET Core Web API & WinForms Client)

## 1. Cấu trúc Solution
- **`MiniSupermarket.API`**: Backend RESTful Web API, quản lý dữ liệu In-Memory và tích hợp Swagger UI.
  - `Models/`: `Category.cs`, `Customer.cs`
  - `Controllers/`: `CategoriesController.cs`, `CustomersController.cs`
- **`MiniSupermarket.WinForms`**: Ứng dụng Desktop Windows Forms tiêu thụ dữ liệu từ API qua `HttpClient` và `System.Net.Http.Json`.
  - `FormCategoryManagement.cs`: Giao diện CRUD & tìm kiếm danh mục nhóm hàng.
  - `FormCustomerManagement.cs`: Giao diện CRUD & tìm kiếm khách hàng thân thiết.

## 2. Hướng dẫn chạy dự án
1. Mở file `Mini-SuperMarket-LeTruongGiang.slnx` bằng Visual Studio.
2. Chuột phải vào Solution -> **Configure Startup Projects...** -> chọn **Multiple startup projects**, đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
3. Nhấn **F5** để khởi chạy đồng thời Web API (`https://localhost:7243/swagger`) và ứng dụng WinForms.
