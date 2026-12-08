# Quản lý cửa hàng quần áo (WPF) - Dự án nhóm môn PRN212

Ứng dụng desktop quản lý cửa hàng quần áo: sản phẩm, hóa đơn, khách hàng, nhập kho, nhà cung cấp, báo cáo doanh thu và cảnh báo hàng sắp hết. Phân quyền 3 cấp **Admin > Quản lý > Nhân viên**.

## Công nghệ
- C#, .NET 8, WPF, mô hình **MVVM**
- Entity Framework Core 8 + SQL Server
- Kiến trúc nhiều lớp: `DataAccessLayer` (Entities, DbContext) → `Repositories` (Generic Repository, Unit of Work) → `Services` (DTO, nghiệp vụ) → `WPFApp` (View, ViewModel)
- Dependency Injection (Microsoft.Extensions.DependencyInjection)

## Chức năng chính
| Nhóm | Chức năng |
|---|---|
| Bán hàng | Tạo hóa đơn, xem chi tiết, cập nhật trạng thái (Chờ xử lý / Hoàn thành / Đã hủy) |
| Danh mục | Sản phẩm và biến thể, danh mục, nhà cung cấp, khách hàng |
| Kho | Phiếu nhập hàng, tồn kho, cảnh báo sắp hết hàng |
| Báo cáo | Doanh thu theo ngày/tháng, sản phẩm bán chạy, báo cáo tồn kho, dashboard |
| Hệ thống | Đăng nhập, quản lý tài khoản (chỉ Admin), phân quyền theo vai trò |

## Cơ sở dữ liệu
10 bảng: `Users, Categories, Suppliers, Customers, Products, ProductVariants, ImportReceipts, ImportDetails, Orders, OrderDetails`.
Script: `Database/QuanLyCuaHangQuanAo.sql` (kèm dữ liệu mẫu). Sơ đồ ERD và Use Case nằm trong thư mục `Database/`.

## Cách chạy
1. Cài Visual Studio 2022 (workload .NET desktop), .NET 8 SDK, SQL Server.
2. Chạy `Database/QuanLyCuaHangQuanAo.sql`.
3. Sửa `WPFApp/appsettings.json` cho đúng tên SQL Server của máy bạn.
4. Mở `QuanLyCuaHangQuanAo.sln`, đặt `WPFApp` làm startup project và chạy.

Tài khoản demo (xem thêm trong `Docs/Kịch bản kiểm thử.docx`): `admin`, `quanly1`, `nhanvien1`.

## Tài liệu
Thư mục `Docs/` gồm báo cáo và kịch bản kiểm thử thủ công cho toàn hệ thống.
