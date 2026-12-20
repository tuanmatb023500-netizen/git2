# Kiến trúc Hệ thống ShopViet (3-Layer Architecture)

ShopViet được xây dựng theo kiến trúc **3 tầng** rõ ràng trên nền **ASP.NET Core 8 MVC**:

1. **Tầng Trình diễn (`QLCuaHangQuanAo.Web`)**
   - 10 MVC Controllers (`Shop`, `Auth`, `BanHang`, `SanPham`, `DanhMuc`, `HoaDon`, `KhachHang`, `NhanVien`, `ThongKe`, `ThongBao`).
   - 2 Layout độc lập: `_ShopLayout.cshtml` (Storefront Be–Nâu–Trắng) và `_Layout.cshtml` (Kênh Người Bán).
   - Cookie Authentication (`ShopVietCookie`) + RBAC 4 vai trò (`Admin`, `NhanVien`, `ThuKho`, `KhachHang`).
2. **Tầng Nghiệp vụ & Truy cập Dữ liệu (`QLCuaHangQuanAo.DAL` & `QLCuaHangQuanAo.Models`)**
   - `QLCuaHangQuanAoDbContext` (EF Core 8) kết hợp `DatabaseHelper` (ADO.NET) cho Transaction trừ/hoàn tồn kho nguyên tử.
   - 6 lớp DAL chuyên biệt (`SanPhamDAL`, `BanHangDAL`, `NguoiDungDAL`, `KhachHangDAL`, `DanhMucDAL`, `ThongKeDAL`).
3. **Tầng Lưu trữ Dữ liệu**
   - **Microsoft SQL Server (9 bảng):** `VaiTro`, `NguoiDung`, `KhachHang`, `DanhMuc`, `ThuongHieu`, `SanPham`, `BienTheSanPham`, `HoaDon`, `ChiTietHoaDon`.
   - **Kho JSON phụ trợ (`App_Data`):** `size_exchanges.json` (`SizeExchangeStore`) và `notifications.json` (`ThongBaoController`).
