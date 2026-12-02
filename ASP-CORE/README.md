# CineShop

CineShop là website cửa hàng phim trực tuyến bằng ASP.NET Core MVC, thực hiện trong bài tập cá nhân môn Phát triển ứng dụng thương mại điện tử. Dữ liệu mẫu gồm 5 phim hư cấu và 3 thể loại.

## Chức năng

- Xem danh mục và chi tiết phim. Tìm theo tên, lọc theo thể loại và sắp xếp theo giá hoặc điểm đánh giá.
- Thêm, sửa, xóa phim và thể loại. Tải poster lên và lưu đường dẫn ảnh trong cơ sở dữ liệu.
- Đăng ký, đăng nhập, đánh giá phim và lưu danh sách yêu thích.
- Thêm phim vào giỏ, đổi số lượng, xóa sản phẩm và tính tổng tiền. Giỏ hàng sử dụng Session.
- Nhập thông tin giao hàng, lưu hóa đơn và chi tiết hóa đơn vào SQL Server, rồi hiển thị mã đơn. Gửi email xác nhận khi môi trường có cấu hình SMTP.

## Công nghệ và cấu trúc

CineShop dùng C#, .NET 10, ASP.NET Core MVC, Razor Views, Entity Framework Core, SQL Server, ASP.NET Core Identity và Bootstrap 5.

| Đường dẫn | Nội dung |
| --- | --- |
| [SourceCode](SourceCode/) | Dự án ASP.NET Core MVC và cấu hình khởi động |
| [Models](SourceCode/Models/) | Model nghiệp vụ và DbContext |
| [Controllers](SourceCode/Controllers/) | Danh mục, giỏ hàng và Checkout |
| [Views](SourceCode/Views/) | Giao diện Razor |
| [wwwroot](SourceCode/wwwroot/) | CSS và bộ poster |
| [Report](Report/) | Dàn ý báo cáo và thư mục ảnh minh chứng |

## Chạy dự án trên máy cá nhân

Cần cài .NET 10 SDK, Git và có một cơ sở dữ liệu SQL Server dành cho phát triển. Có thể dùng Visual Studio Code với C# Dev Kit.

### 1. Khôi phục dự án

Mở terminal ở thư mục gốc của repository.

```powershell
cd ASP-CORE/SourceCode
dotnet --version
dotnet restore
dotnet tool install --global dotnet-ef --version "10.0.*"
```

Nếu đã cài `dotnet-ef`, dùng `dotnet tool update --global dotnet-ef --version "10.0.*"` khi cần cập nhật.

### 2. Cấu hình SQL Server

Đặt chuỗi kết nối bằng User Secrets. Thay các giá trị mẫu bằng thông tin cơ sở dữ liệu phát triển của bạn. Giữ chuỗi kết nối thật và mật khẩu ngoài repository.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

### 3. Áp dụng migration và khởi động

Chạy lệnh tạo migration khi bản sao dự án chưa có thư mục `Migrations`. Sau khi có migration, chạy `database update` để cập nhật cơ sở dữ liệu đã cấu hình.

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet build
dotnet run
```

Mở địa chỉ tại dòng `Now listening on` trong terminal. Trang mặc định hiển thị danh mục phim.

## Đóng gói để triển khai trên Somee

Từ thư mục `ASP-CORE/SourceCode`, tạo bản Release.

```powershell
dotnet publish -c Release -o ./publish
```

Nén **nội dung bên trong** thư mục `publish` để `web.config`, `CineShop.dll` và `wwwroot` nằm ngay ở cấp đầu của ZIP. Website hosting cần hỗ trợ ASP.NET Core 10. Thiết lập `ConnectionStrings__DefaultConnection` trong môi trường hosting. Nếu bật email, cấu hình thêm `Email__Address` và `Email__AppPassword`. Giữ gói publish và thông tin đăng nhập ngoài repository.

## Kết quả kiểm tra và trạng thái

- Đã build mã nguồn ở commit `6999e61` bằng .NET SDK 10.0.100 và chạy trên SQL Server thử nghiệm.
- Đã kiểm tra danh mục, thêm thể loại, tải poster, cập nhật giỏ và hoàn tất Checkout. Đơn thử gồm hai dòng phim, có tổng 190.000 đồng và đã được đối chiếu trong SQL Server.
- Dashboard Somee đã có website và cơ sở dữ liệu. Lần kiểm tra gần nhất, thư mục website mới có tệp `default.asp`. Chưa xác nhận CineShop chạy công khai hoặc gửi được email xác nhận.
- Bản hiện tại dành cho môi trường học tập. Cần bổ sung phân quyền cho thao tác quản lý phim và thể loại trước khi triển khai công khai.
