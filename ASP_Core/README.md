# KhungPhim - ASP.NET Core MVC

## 1. Thông tin sinh viên

- Họ và tên: Trần Quang Khải
- MSSV: 31241027671
- Trường: Đại học Kinh tế TP. Hồ Chí Minh (UEH)
- Học phần: Phát triển ứng dụng TMĐT
- Giảng viên: TS. Nguyễn Mạnh Tuấn

## 2. Giới thiệu dự án

KhungPhim là website thương mại điện tử bán phim,
được xây dựng bằng ASP.NET Core MVC.

Website hỗ trợ quản lý danh mục phim, thể loại,
hình ảnh sản phẩm, giỏ hàng và đặt hàng trực tuyến.

Giao diện được thiết kế theo phong cách điện ảnh
với tông màu đen và đỏ chủ đạo.

## 3. Công nghệ sử dụng

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- Razor View Engine
- HTML, CSS, JavaScript
- Bootstrap 5
- Session
- Gmail SMTP
- Somee Hosting
- Git và GitHub

## 4. Chức năng chính

- Đăng ký, đăng nhập và đăng xuất.
- Quản lý phim: thêm, xem, sửa và xóa.
- Quản lý thể loại phim.
- Kiểm tra dữ liệu nhập.
- Upload và hiển thị poster phim.
- Hiển thị danh mục phim.
- Thêm và xóa sản phẩm trong giỏ hàng.
- Cập nhật số lượng và tính tổng tiền.
- Nhập thông tin giao hàng và Checkout.
- Lưu đơn hàng vào SQL Server.
- Tích hợp gửi email xác nhận đơn hàng.
- Giao diện responsive.
- Slideshow phim gợi ý tự động cập nhật từ cơ sở dữ liệu.

## 5. Cấu trúc thư mục

ASP-CORE/
README.md
SourceCode/
Areas/
Controllers/
Data/
Extension/
Migrations/
Models/
Properties/
Validation/
Views/
wwwroot/
Program.cs
appsettings.example.json
Report/
BaiTap_CaNhan_ASP_CORE_LMS.docx

## 6. Hướng dẫn chạy dự án

### Yêu cầu môi trường

- .NET SDK 10
- SQL Server
- Visual Studio Code hoặc Visual Studio

### Cài đặt

1. Clone repository:

   git clone https://github.com/subom125/Tuan3.git

2. Di chuyển đến thư mục mã nguồn:

   cd Tuan3/ASP-CORE/SourceCode

3. Sao chép appsettings.example.json thành
   appsettings.json và điền thông tin SQL Server
   của môi trường thực hiện.

4. Khôi phục thư viện:

   dotnet restore

5. Cài dotnet-ef phiên bản tương thích .NET 10
   nếu chưa có, sau đó cập nhật cơ sở dữ liệu:

   dotnet ef database update

6. Chạy ứng dụng:

   dotnet run

7. Truy cập địa chỉ localhost hiển thị trong Terminal.

## 7. Triển khai website

- Hosting: Somee
- Database: Microsoft SQL Server
- Website:
  http://uehptudw31241027671.somee.com/

## 8. Báo cáo thực hành

Báo cáo Word và ảnh minh chứng được trình bày
trong thư mục Report.

## 9. Bảo mật cấu hình

Thông tin đăng nhập SQL Server và Gmail App Password
không được công khai trong repository.

File appsettings.example.json chỉ chứa cấu hình mẫu.

## 10. Hướng phát triển

- Phân quyền quản trị viên và khách hàng.
- Bổ sung tìm kiếm và lọc phim nâng cao.
- Quản lý lịch sử đơn hàng.
- Tích hợp thanh toán trực tuyến.
- Nâng cao bảo mật và hiệu năng hệ thống.
