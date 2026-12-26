# MiniSupermarket

Đồ án quản lý siêu thị mini gồm backend ASP.NET Core Web API và giao diện Windows Forms trên .NET 8. Hệ thống quản lý nhóm hàng, sản phẩm, khách hàng, tài khoản và hóa đơn bằng SQL Server/EF Core, xác thực JWT và phân quyền Admin/Cashier/Warehouse.

## Cấu trúc Solution

- `MiniSupermarket.API`: ASP.NET Core Web API, JWT, EF Core SQL Server, các model/controller nghiệp vụ và migration Code-First.
- `MiniSupermarket.WinForms`: ứng dụng desktop gồm `FormLogin`, `FormMainShell` và các màn hình `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`; `ApiModels.cs` chứa DTO, `SessionManager.cs` quản lý JWT và client gọi API.
- `Mini-SuperMarket-LeTruongGiang.sln`: solution gồm hai project trên.

Dữ liệu được lưu trong SQL Server database `MiniSupermarketDb`; dữ liệu mẫu được khai báo bằng `HasData` trong `SupermarketDbContext` và được thêm khi chạy migration.

## Chức năng

### Nhóm hàng

- Xem/tải danh sách, tìm theo tên, thêm mới, cập nhật tên/mô tả và xóa sau khi xác nhận.
- Tên bắt buộc, tối đa 100 ký tự; mô tả tối đa 255 ký tự.

### Khách hàng

- Xem/tải danh sách, tìm theo tên hoặc số điện thoại, thêm mới, cập nhật và xóa.
- Tên bắt buộc, tối đa 100 ký tự; số điện thoại bắt buộc, tối đa 15 ký tự và được kiểm tra theo mẫu `0` kèm 9 chữ số; địa chỉ tối đa 200 ký tự.
- Điểm tích lũy mặc định là 0; hạng mặc định là Chuẩn (tối đa 50 ký tự). Hạng có thể chọn: Chuẩn, Bạc, Vàng, Bạch Kim.
- Số điện thoại phải duy nhất; trùng số điện thoại API trả `409 Conflict`.

### Sản phẩm (Buổi 3)

- Xem danh sách sản phẩm kèm nhóm hàng, xem chi tiết, tìm theo tên/mã vạch và lọc theo nhóm hàng.
- Thêm, cập nhật, xóa sản phẩm; API kiểm tra nhóm hàng tồn tại trước khi thêm hoặc sửa.
- Sản phẩm có mã vạch, tên, giá, số lượng tồn và khóa ngoại `CategoryId`.

## SQL Server và EF Core Code-First (Buổi 3)

Database có sáu bảng nghiệp vụ: `Users` (tài khoản/nhân viên), `Categories` (nhóm hàng), `Products` (sản phẩm), `Customers` (khách hàng), `Orders` (hóa đơn) và `OrderDetails` (chi tiết hóa đơn). `Orders.UserId` tham chiếu `Users`, `Orders.CustomerId` tham chiếu tùy chọn `Customers`, `OrderDetails.OrderId` tham chiếu `Orders`, và `OrderDetails.ProductId` tham chiếu `Products`; `Products.CategoryId` tham chiếu `Categories`. Username, mã hóa đơn và số điện thoại có unique index. Seed có 5 nhóm hàng, 14 sản phẩm, 8 khách hàng và 17 tài khoản (Admin, Cashier, Warehouse); dữ liệu gốc, một hóa đơn mẫu và hai dòng chi tiết hóa đơn được giữ lại.

Connection string giữ nguyên SQL Server LocalDB: `(localdb)\MSSQLLocalDB`, database `MiniSupermarketDb`. Cài workload SQL Server Express LocalDB và đảm bảo instance `MSSQLLocalDB` sẵn sàng trước khi cập nhật database hoặc chạy API.

Để tạo database hoặc cập nhật database đang có trong Visual Studio:

1. Mở **Tools → NuGet Package Manager → Package Manager Console**.
2. Chọn `MiniSupermarket.API` làm **Default project** và đảm bảo API là **Startup Project**.
3. Chạy lệnh để áp dụng lần lượt các migration đã có (không tạo migration InitialCreate trùng tên):

```powershell
Update-Database
```

Thư mục `MiniSupermarket.API/Migrations` giữ các migration `InitialCreate`, `AlignBuoi3SchemaAndCustomerSeed`, `AddUsersOrdersTables`, `AddMoreSampleData` và `SyncBuoi4Users`. Migration cuối cập nhật admin_backup và thêm ware05/supervisor. Khi pull code mới, chọn `MiniSupermarket.API` làm Default project trong Package Manager Console rồi chạy `Update-Database` để áp dụng các migration còn pending; không cần tạo lại migration:

```powershell
Update-Database
```

Khi thay đổi schema sau này, tạo migration mới rồi cập nhật database:

```powershell
Add-Migration <MigrationName>
Update-Database
```

Có thể dùng .NET CLI từ thư mục solution (cài EF CLI một lần nếu máy chưa có):

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update --project MiniSupermarket.API
```

## JWT và phân quyền

`FormLogin` gửi thông tin đăng nhập đến `POST /api/auth/login`. `AuthController` tra cứu User trong SQL Server, băm mật khẩu bằng SHA-256, chặn tài khoản không hoạt động và phát hành JWT có thời hạn 2 giờ. `SessionManager` lưu token/vai trò và gắn `Authorization: Bearer <token>` cho các request từ các form quản lý.

Tất cả tài khoản kiểm thử dùng mật khẩu `123456`:

| Tên đăng nhập | Vai trò | Trạng thái |
|---|---|---|
| `admin`, `admin01`, `admin02`, `admin_backup`, `supervisor` | Admin | Hoạt động |
| `cashier`, `cashier01`, `cashier02`, `cashier03`, `cashier04`, `cashier05`, `cashier06` | Cashier | Hoạt động |
| `ware01`, `ware02`, `ware03`, `ware04`, `ware05` | Warehouse | Hoạt động |

- **Admin:** POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo và Quản trị tài khoản.
- **Cashier:** POS và Khách hàng; thanh toán và tra cứu sản phẩm/khách hàng.
- **Warehouse:** Danh mục và Sản phẩm; không có lối vào màn hình khách hàng.
- Chỉ Admin xem báo cáo, quản lý tài khoản và xóa sản phẩm/khách hàng. Server cũng áp dụng `[Authorize(Roles = "Admin")]` cho chức năng Admin.
- Swagger dùng HTTP Bearer/JWT. Đăng nhập qua endpoint trên, sao chép token vào nút **Authorize**; Swagger tự thêm tiền tố Bearer.

Khóa ký JWT mẫu được cấu hình tại `MiniSupermarket.API/appsettings.json`. Với triển khai thực tế, hãy thay khóa mẫu bằng secret an toàn được quản lý ngoài mã nguồn.

## API

API HTTP mặc định: `http://localhost:5091`; Swagger UI: `http://localhost:5091/swagger`.

| Method | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `POST` | `/api/auth/login` | Công khai | Đăng nhập và nhận JWT |
| `GET` | `/api/categories` | Admin, Warehouse | Danh sách nhóm hàng |
| `GET` | `/api/categories/{id}` | Admin, Warehouse | Chi tiết nhóm hàng |
| `GET` | `/api/categories/search?keyword={keyword}` | Admin, Warehouse | Tìm nhóm hàng |
| `POST` | `/api/categories` | Admin, Warehouse | Thêm nhóm hàng |
| `PUT` | `/api/categories/{id}` | Admin, Warehouse | Sửa nhóm hàng |
| `DELETE` | `/api/categories/{id}` | Admin, Warehouse | Xóa nhóm hàng |
| `GET` | `/api/categories/admin-dashboard` | Admin | Endpoint dashboard |
| `GET` | `/api/categories/staff-pos` | Admin, Cashier | Endpoint POS |
| `GET` | `/api/customers` | Admin, Cashier | Danh sách khách hàng |
| `GET` | `/api/customers/{id}` | Admin, Cashier | Chi tiết khách hàng |
| `GET` | `/api/customers/search?keyword={keyword}` | Admin, Cashier | Tìm khách hàng |
| `POST` | `/api/customers` | Admin, Cashier | Thêm khách hàng |
| `PUT` | `/api/customers/{id}` | Admin, Cashier | Sửa khách hàng |
| `DELETE` | `/api/customers/{id}` | Admin | Xóa khách hàng |
| `GET` | `/api/products` | Người dùng đã xác thực | Danh sách sản phẩm kèm nhóm hàng |
| `GET` | `/api/products/{id}` | Người dùng đã xác thực | Chi tiết sản phẩm |
| `GET` | `/api/products/search?keyword={keyword}` | Người dùng đã xác thực | Tìm theo tên hoặc mã vạch |
| `GET` | `/api/products/barcode/{barcode}` | Người dùng đã xác thực | Tra cứu sản phẩm bằng barcode cho POS |
| `GET` | `/api/products/by-category/{categoryId}` | Người dùng đã xác thực | Lọc sản phẩm theo nhóm hàng |
| `POST` | `/api/products` | Admin, Warehouse | Thêm sản phẩm |
| `PUT` | `/api/products/{id}` | Admin, Warehouse | Cập nhật sản phẩm |
| `DELETE` | `/api/products/{id}` | Admin | Xóa sản phẩm |
| `GET` | `/api/ado-products/barcode/{barcode}` | Công khai | ADO.NET SqlDataReader tra cứu sản phẩm theo mã vạch |
| `GET` | `/api/ado-products/disconnected-cache` | Công khai | ADO.NET DataTable tải danh sách sản phẩm |
| `GET` | `/api/ado-products/filter-stock?minStock={minStock}` | Công khai | ADO.NET lọc tồn kho thấp |
| `GET` | `/api/ado-products/count-by-category` | Công khai | ADO.NET đếm sản phẩm theo nhóm hàng |
| `GET` | `/api/reports/revenue-by-cashier` | Công khai | Báo cáo doanh thu theo thu ngân bằng Stored Procedure |
| `GET` | `/api/reports/revenue-by-date-range?fromDate={yyyy-MM-dd}&toDate={yyyy-MM-dd}` | Công khai | Báo cáo doanh thu theo khoảng ngày |
| `GET` | `/api/reports/top-5-products` | Công khai | Top 5 sản phẩm bán chạy |
| `POST` | `/api/checkout` | Công khai (phục vụ thực hành) | Thanh toán và cập nhật kho/điểm trong SqlTransaction |
| `DELETE` | `/api/checkout/cancel/{orderId}` | Công khai (phục vụ thực hành) | Hủy hóa đơn, hoàn kho và điểm trong SqlTransaction |
| `GET` | `/api/users` | Admin | Danh sách tài khoản, không trả mật khẩu |
| `POST` | `/api/users` | Admin | Tạo tài khoản |
| `PUT` | `/api/users/{id}/reset-password` | Admin | Đặt lại mật khẩu |
| `PATCH` | `/api/users/{id}/toggle-active` | Admin | Khóa/mở khóa tài khoản (không tự khóa chính mình) |
| `GET` | `/api/orders` | Admin, Cashier | Danh sách hóa đơn |
| `GET` | `/api/orders/details?keyword={keyword}` | Admin, Cashier | Toàn bộ chi tiết, tìm theo mã hóa đơn hoặc tên sản phẩm |
| `GET` | `/api/orders/{orderId}/details` | Admin, Cashier | Chi tiết của một hóa đơn |
| `POST` | `/api/orders/checkout` | Admin, Cashier | Thanh toán, trừ tồn kho, ghi hóa đơn và cập nhật điểm |
| `GET` | `/api/orders/quick-report?date={yyyy-MM-dd}` | Admin | Báo cáo doanh thu và sản phẩm bán chạy theo ngày |

## Buổi 4: POS, tài khoản và phân quyền

`FormMainShell` là cửa sổ chính sau đăng nhập; điều hướng theo vai trò tới `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormOrderManagement`, `FormOrderDetailManagement`, `FormQuickReport` và `FormUserManagement`. Admin và Cashier có thể mở riêng màn hình quản lý hóa đơn và tìm kiếm toàn bộ chi tiết hóa đơn; Warehouse không thấy hai nút này. POS tra cứu barcode, liên kết khách hàng theo số điện thoại và gửi thanh toán tới API. Báo cáo xem số hóa đơn, doanh thu và sản phẩm bán chạy; quản trị tài khoản cho phép Admin tạo user, đặt lại mật khẩu và khóa/mở khóa.

## Buổi 5: ADO.NET, Stored Procedure và SqlTransaction

`Lab05_Tiet1_AdoNet` là ứng dụng console thực hành `ExecuteScalar`, `ExecuteNonQuery` với tham số, `SqlDataReader` và kiểm chứng `SqlTransaction.Rollback`; chạy bằng `dotnet run --project Lab05_Tiet1_AdoNet`.

`AdoProductController` minh họa truy vấn SQL trực tiếp bằng `Microsoft.Data.SqlClient`: `SqlDataReader` cho tra cứu barcode/lọc tồn kho và `DataTable`/`SqlDataAdapter` cho cache disconnected/đếm sản phẩm theo nhóm hàng. `ReportsController` gọi Stored Procedure để báo cáo doanh thu theo thu ngân/khoảng ngày và top 5 sản phẩm bán chạy. `CheckoutController` minh họa thanh toán/hủy hóa đơn bằng `SqlTransaction`, lấy đơn giá từ database và hoàn tác các thay đổi nếu giao dịch lỗi.

Các endpoint ADO.NET và checkout gồm `/api/ado-products/*`, `/api/reports/*` và `/api/checkout/*`. Trước khi gọi endpoint báo cáo, mở `Scripts/Buoi5_StoredProcedures.sql` trong SSMS, kết nối tới `(localdb)\\MSSQLLocalDB` và chạy script trên database `MiniSupermarketDb` để tạo ba Stored Procedure. Script sẽ thay thế các Stored Procedure cùng tên nếu đã tồn tại. Các endpoint đang để công khai để thực hành trên Swagger; cần thêm xác thực/phân quyền trước khi triển khai thực tế.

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
