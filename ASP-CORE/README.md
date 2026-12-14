# Website Bán Phim Trực Tuyến – ASP.NET Core MVC (.NET 10)

- **Sinh viên thực hiện:** Phạm Đức Tài
- **MSSV:** `33241026156`
- **Môn học:** Phát triển ứng dụng Thương mại Điện tử (UEH)
- **Tên dự án:** `33241026156_PhamDucTai`

---

## 1. Mục tiêu website

Xây dựng ứng dụng web thương mại điện tử bán phim trực tuyến theo kiến trúc **ASP.NET Core MVC (.NET 10)**, kết nối cơ sở dữ liệu **SQL Server** trên Somee, đáp ứng đầy đủ quy trình kinh doanh trực tuyến từ quản trị danh mục/sản phẩm, xác thực tài khoản khách hàng, quản lý giỏ hàng trên Session đến thanh toán lưu đơn hàng và gửi email xác nhận tự động.

---

## 2. Công nghệ sử dụng

- **Framework:** `.NET 10 (net10.0)` – ASP.NET Core MVC
- **ORM & CSDL:** Entity Framework Core `10.0.*` (Code-First Migrations) & Microsoft SQL Server (Somee)
- **Xác thực người dùng:** ASP.NET Core Identity (Individual Accounts)
- **Giao diện (UI):** Bootstrap 5, Razor Views (Responsive trên Desktop & Mobile)
- **Quản lý phiên & Giỏ hàng:** ASP.NET Core Session (`ISession`) kết hợp `Microsoft.AspNetCore.Mvc.NewtonsoftJson` (`ReferenceLoopHandling.Ignore`)
- **Gửi Email:** `System.Net.Mail.SmtpClient` qua Gmail SMTP (Port `587`, `EnableSsl = true`)

---

## 3. Chức năng chính

1. **Xác thực & Quản lý tài khoản (Identity):**
   - Đăng ký tài khoản mới, xác nhận tài khoản, đăng nhập và đăng xuất, lưu trữ trên các bảng `AspNetUsers`, `AspNetRoles`,...
2. **Quản lý Thể loại phim (`Genres`):**
   - Thêm, xem, sửa, xóa thể loại phim (`GenresController`).
3. **Quản lý Phim (`Movies`) & Upload hình ảnh:**
   - Thêm, xem chi tiết, sửa, xóa phim (`MoviesController`).
   - Kiểm tra dữ liệu đầu vào bằng Data Annotations và Custom Validation:
     - `CheckDateGreaterThanTodayAttribute`: Ngày phát hành phải lớn hơn ngày hiện tại.
     - `GenreAttribute`: Kiểm tra mã thể loại tồn tại trong CSDL.
   - Upload hình ảnh poster (`.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`) lưu vào `wwwroot/images/` với tên GUID duy nhất; tự động dùng `/images/no-image.jpg` khi không chọn ảnh và giữ nguyên ảnh cũ khi chỉnh sửa không thay đổi ảnh.
4. **Hiển thị danh sách sản phẩm:**
   - Giao diện lưới sản phẩm **Bootstrap 5** (`col-md-4 mb-4`), hiển thị đầy đủ poster, tiêu đề, thể loại, ngày phát hành (`dd/MM/yyyy`), xếp hạng, mô tả, giá bán và nút **Mua**.
5. **Giỏ hàng (Shopping Cart – Session):**
   - Thêm phim vào giỏ hàng (`AddToCart`), tự động cộng dồn số lượng nếu trùng phim, xóa phim khỏi giỏ (`RemoveFromCart`), tự động tính tổng tiền.
   - Hiển thị tóm tắt số lượng & tổng tiền giỏ hàng trực tiếp trên thanh điều hướng (`Summary.cshtml` nhúng trong `_LoginPartial.cshtml`).
6. **Thanh toán & Gửi Email xác nhận (`Checkout`):**
   - Kiểm tra giỏ hàng trống, thu thập thông tin giao hàng (`ShippingDetail`).
   - Lưu đồng bộ `HoaDon`, `ChiTietHoaDon` và `ShippingDetail` vào SQL Server.
   - Tạo nội dung email HTML an toàn bằng `WebUtility.HtmlEncode`, gửi email xác nhận đơn hàng qua Gmail SMTP, xóa Session giỏ hàng và hiển thị trang `CheckoutCompleted`.

---

## 4. Cấu trúc thư mục

```text
ASP-CORE/
├── README.md
└── SourceCode/
    └── 33241026156_PhamDucTai/
        ├── Controllers/
        │   ├── HomeController.cs
        │   ├── GenresController.cs
        │   └── MoviesController.cs
        ├── Data/
        │   ├── ApplicationDbContext.cs
        │   └── Migrations/
        │       ├── ..._InitialCreate.cs
        │       ├── ..._Movie.cs
        │       └── ..._HoaDonAndShipping.cs
        ├── Extension/
        │   ├── EmailServiceNew.cs
        │   └── SessionExtensions.cs
        ├── Models/
        │   ├── ChiTietHoaDon.cs
        │   ├── ErrorViewModel.cs
        │   ├── Genre.cs
        │   ├── HoaDon.cs
        │   ├── Movie.cs
        │   └── ShippingDetail.cs
        ├── Validation/
        │   ├── CheckDateGreaterThanTodayAttribute.cs
        │   └── GenreAttribute.cs
        ├── Views/
        │   ├── Genres/
        │   ├── Home/
        │   ├── Movies/
        │   │   ├── Index.cshtml
        │   │   ├── Create.cshtml
        │   │   ├── Edit.cshtml
        │   │   ├── Details.cshtml
        │   │   ├── Delete.cshtml
        │   │   ├── AddToCart.cshtml
        │   │   ├── Summary.cshtml
        │   │   ├── Checkout.cshtml
        │   │   └── CheckoutCompleted.cshtml
        │   └── Shared/
        │       ├── _Layout.cshtml
        │       └── _LoginPartial.cshtml
        ├── wwwroot/
        │   ├── css/
        │   ├── images/
        │   │   └── no-image.jpg
        │   └── js/
        ├── .gitignore
        ├── 33241026156_PhamDucTai.csproj
        ├── Program.cs
        └── appsettings.example.json
```

---

## 5. Hướng dẫn cấu hình `appsettings.json`

File `appsettings.json` chứa thông tin nhạy cảm (chuỗi kết nối SQL Server và mật khẩu ứng dụng Gmail) nên được chặn bởi `.gitignore` và **không đưa lên GitHub**.

1. Sao chép file mẫu `appsettings.example.json` thành `appsettings.json` trong thư mục `SourceCode/33241026156_PhamDucTai/`:
   ```powershell
   Copy-Item appsettings.example.json appsettings.json
   ```
2. Mở `appsettings.json` và điền thông tin thực tế của bạn:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "workstation id=<YOUR_DB_HOST>.mssql.somee.com;packet size=4096;user id=<YOUR_SQL_LOGIN>;pwd=<YOUR_SQL_PASSWORD>;data source=<YOUR_DB_HOST>.mssql.somee.com;persist security info=False;initial catalog=<YOUR_DB_NAME>;TrustServerCertificate=True"
     },
     "Email": {
       "Address": "your-email@gmail.com",
       "AppPassword": "your-16-char-gmail-app-password"
     },
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     },
     "AllowedHosts": "*"
   }
   ```
   - **Lưu ý SQL Server (Somee):** Nhớ giữ `;TrustServerCertificate=True` ở cuối chuỗi `DefaultConnection`.
   - **Lưu ý Gmail SMTP:** Sử dụng **App Password** (16 ký tự tạo từ Google Account → Security → 2-Step Verification → App passwords), không dùng mật khẩu đăng nhập Gmail thông thường. Nếu chưa cấu hình mục `Email`, chức năng lưu đơn hàng vào CSDL vẫn hoạt động bình thường.

---

## 6. Hướng dẫn chạy Migration & Khởi chạy dự án

### Yêu cầu môi trường
- **.NET 10 SDK** (`net10.0`)
- Công cụ EF Core CLI ghim phiên bản `10.0.*`:
  ```powershell
  dotnet tool install --global dotnet-ef --version 10.0.*
  ```

### Các bước chạy cục bộ (Local)

1. Di chuyển vào thư mục dự án:
   ```powershell
   cd ASP-CORE/SourceCode/33241026156_PhamDucTai
   ```
2. Khôi phục các gói NuGet:
   ```powershell
   dotnet restore
   ```
3. Cập nhật cơ sở dữ liệu theo toàn bộ Migrations có sẵn (`InitialCreate`, `Movie`, `HoaDonAndShipping`):
   ```powershell
   dotnet ef database update
   ```
4. Tin cậy chứng chỉ HTTPS phát triển (chỉ cần chạy lần đầu):
   ```powershell
   dotnet dev-certs https --trust
   ```
5. Khởi chạy ứng dụng:
   ```powershell
   dotnet run --launch-profile https
   ```
   Sau đó truy cập trình duyệt tại `https://localhost:7091` (hoặc `http://localhost:5249`).

### Đóng gói (Publish) để triển khai lên Somee
```powershell
dotnet publish -c Release -o ./publish
```
Nén toàn bộ nội dung bên trong thư mục `./publish` thành file `publish.zip` (nhớ đảm bảo có `appsettings.json` chứa thông tin kết nối sản xuất khi deploy) và upload lên Hosting Somee.
