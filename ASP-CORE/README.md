# CineShop
Cửa hàng phim trực tuyến — ASP.NET Core MVC, .NET 10, EF Core, SQL Server, Identity, Bootstrap 5.
## Chạy local
Mở terminal tại ASP-CORE/SourceCode.
```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version "10.0.*"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True"
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet build
dotnet run
```
Mở URL Now listening on. Nếu tool đã cài, dùng update thay install.
## Email tùy chọn
Đặt Email:Address và Email:AppPassword bằng dotnet user-secrets set. Không commit secrets.
## Chức năng
Danh sách phim, CRUD phim/thể loại, upload ảnh, Identity, giỏ hàng Session, cập nhật số lượng, checkout lưu đơn và gửi email tùy cấu hình. Có 5 phim giả tưởng và 3 thể loại seed; thay ảnh mặc định bằng ảnh phù hợp do sinh viên chọn.
## Hosting
dotnet publish -c Release -o ./publish
Cấu hình ConnectionStrings__DefaultConnection, Email__Address và Email__AppPassword tại môi trường hosting. Nén nội dung publish và tải lên Somee có runtime .NET 10 phù hợp. Không commit bản publish.
## Cấu trúc
SourceCode: Models, Controllers, Views, wwwroot. Report: minh chứng và báo cáo.
## Trạng thái
Mã nguồn chưa được build hoặc kiểm thử trên SQL Server thực. Migration cần sinh bằng lệnh trên. Chưa triển khai hosting, chưa xác nhận email. Repo mới khác yêu cầu dùng repo hiện có. CRUD hiện mở cho mọi người dùng, chỉ phù hợp demo học tập; cần phân quyền trước khi triển khai công khai.
