# BÁO CÁO G1: PHÂN TÍCH VÀ ĐẶC TẢ CHỨC NĂNG HỆ THỐNG
**ĐỀ TÀI: HỆ THỐNG QUẢN LÝ BÁN HÀNG CỬA HÀNG QUẦN ÁO — SHOPVIET**

---

## 1. Giới thiệu tổng quan
Hệ thống **Quản lý cửa hàng quần áo (Clothing Store Management System)** được phát triển nhằm tự động hóa quy trình quản lý kinh doanh thời trang, từ việc nhập kho, quản lý danh mục phân loại quần áo (size, màu sắc, chất liệu), quản lý bán hàng tại quầy (POS), theo dõi tồn kho, đến tổng hợp báo cáo doanh thu và quản lý nhân sự - khách hàng.

### Mục tiêu đề tài:
- Giảm thiểu sai sót khi kiểm kê hàng hóa đa dạng chủng loại, kích thước, màu sắc.
- Tối ưu hóa quy trình bán lẻ tại quầy, xuất hóa đơn nhanh chóng.
- Phân quyền chặt chẽ giữa Quản trị viên (Admin) và Nhân viên bán hàng (Staff).
- Cung cấp số liệu thống kê trực quan để chủ cửa hàng ra quyết định nhập hàng và kinh doanh kịp thời.

---

## 2. Phân tích yêu cầu hệ thống

### 2.1. Yêu cầu chức năng (Functional Requirements)
Hệ thống được chia thành 7 phân hệ chính phục vụ **Website Bán Quần Áo Trực Tuyến TMĐT (`/Shop`)**, **Kênh Người Bán (Seller Centre)** & **Bán hàng tại quầy (POS)**:

0. **Phân hệ Trang Bán Hàng Online TMĐT (`/Shop`):**
   - Giao diện phong cách thời trang **Elegant Minimalist (Be `#F5F0E8` – Nâu `#594638` – Trắng `#FFFFFF`)**: Header nền trắng, Slider 3 banner ảnh thật chuyển mượt, 7 danh mục bo góc nhẹ, Flash Sale đếm ngược, Thương Hiệu Chính Hãng (6 hãng), Lưới 6 cột 140 sản phẩm (20 SP/danh mục — 140 ảnh không trùng SHA256), Bảng quy đổi Size, Đánh giá 5 sao, Giỏ hàng tích chọn + Voucher, Đặt hàng COD/VietQR, Tài khoản Người mua (Số đo & Size cá nhân, Địa chỉ, Kho Voucher, Thông báo) & Đơn mua 5 trạng thái (Mua lại & Đổi Size 7 ngày).

1. **Phân hệ Xác thực & Phân quyền (Authentication & Authorization):**
   - Đăng nhập, đăng ký thành viên, đăng xuất, đổi mật khẩu.
   - Phân quyền theo 4 vai trò chuẩn:
     - `Admin` (Chủ shop / Quản trị viên): Toàn quyền quản trị nhân sự, danh mục, 140 sản phẩm, doanh thu, đơn hàng & POS.
     - `NhanVien` (Thu ngân / Nhân viên đơn hàng): Duyệt đơn hàng Online, bán hàng POS, in hóa đơn, quản lý hồ sơ khách hàng.
     - `QuanLyKho` (Thủ kho): Quản lý 140 sản phẩm, danh mục & hãng, nhập kho biến thể size/màu, theo dõi cảnh báo hết hàng (không truy cập đơn hàng & khách hàng).
     - `KhachHang` (Khách hàng Online): Mua sắm trực tuyến, áp mã giảm giá, đặt đơn COD/VietQR, theo dõi đơn mua & tích điểm VIP.

2. **Phân hệ Quản lý Danh mục & Sản phẩm (Catalog & Product Management):**
   - Quản lý danh mục loại áo, quần, phụ kiện (CRUD).
   - Quản lý thương hiệu / nhà sản xuất (CRUD).
   - Quản lý thông tin chi tiết sản phẩm thời trang: Mã SP, Tên SP, Giá nhập, Giá bán, Danh mục, Thương hiệu, Mô tả, Hình ảnh.
   - Quản lý biến thể sản phẩm (SKU theo Size: S, M, L, XL, XXL và Màu sắc: Đen, Trắng, Xanh, Đỏ... kèm số lượng tồn kho từng loại).

3. **Phân hệ Quản lý Bán hàng tại quầy (Point of Sale - POS):**
   - Giao diện bán hàng trực quan, hỗ trợ chọn sản phẩm nhanh hoặc tìm theo tên / mã.
   - Chọn thuộc tính biến thể (Size/Màu) khi thêm vào đơn.
   - Tự động tính tổng tiền, chiết khấu / giảm giá, thuế VAT, tiền khách đưa, tiền thừa trả lại.
   - Chọn khách hàng hoặc tạo nhanh khách hàng mới.
   - Thanh toán và lưu hóa đơn, tự động trừ số lượng tồn kho trong database bằng Transaction.
   - Hỗ trợ in hóa đơn bán hàng cho khách.

4. **Phân hệ Quản lý Hóa đơn & Khách hàng (Invoice & Customer):**
   - Tra cứu danh sách hóa đơn theo ngày, nhân viên lập, khách hàng.
   - Xem chi tiết từng hóa đơn bán hàng.
   - Quản lý danh sách khách hàng, lịch sử mua sắm và điểm tích lũy.

5. **Phân hệ Quản lý Nhân viên & Người dùng (Staff Management):**
   - Thêm mới, chỉnh sửa, khóa tài khoản nhân viên.
   - Phân bổ chức vụ và quyền hạn.

6. **Phân hệ Thống kê & Báo cáo (Dashboard & Analytics):**
   - Thống kê tổng doanh thu hôm nay, trong tuần, trong tháng.
   - Biểu đồ biến động doanh thu theo tháng (Chart.js).
   - Thống kê Top 5 sản phẩm thời trang bán chạy nhất.
   - Cảnh báo các mặt hàng có số lượng tồn kho dưới ngưỡng an toàn (sắp hết hàng).

### 2.2. Yêu cầu phi chức năng (Non-Functional Requirements)
- **Hiệu năng:** Thời gian phản hồi trang dưới 1 giây; xử lý giao dịch thanh toán POS dưới 500ms.
- **Bảo mật:** Mật khẩu được mã hóa an toàn; ngăn chặn tấn công SQL Injection thông qua EF Core / Parameterized Query; phòng chống CSRF; kiểm tra quyền truy cập trên cả View và Controller.
- **Tính toàn vẹn dữ liệu:** Sử dụng Database Transaction khi tạo hóa đơn và cập nhật số lượng tồn kho để tránh tranh chấp và sai lệch tồn kho.
- **Khả năng mở rộng & Bảo trì:** Áp dụng mô hình đa tầng chuẩn MVC và DAL (Data Access Layer), mã nguồn viết bằng C# .NET 8 LTS, dễ dàng bảo trì và nâng cấp.

---

## 3. Biểu đồ Use Case tổng thể

```mermaid
flowchart LR
    Admin([Quản trị viên])
    Staff([Nhân viên bán hàng])

    subgraph "HỆ THỐNG QUẢN LÝ CỬA HÀNG QUẦN ÁO"
        UC_Login(Đăng nhập / Đổi mật khẩu)
        UC_POS(Bán hàng tại quầy - POS)
        UC_Invoice(Xem & In hóa đơn)
        UC_Customer(Quản lý khách hàng)
        
        UC_Product(Quản lý Quần áo & Biến thể Size/Màu)
        UC_Category(Quản lý Danh mục & Thương hiệu)
        UC_Staff(Quản lý Nhân viên & Phân quyền)
        UC_Report(Xem Báo cáo Doanh thu & Tồn kho)
    end

    Staff --> UC_Login
    Staff --> UC_POS
    Staff --> UC_Invoice
    Staff --> UC_Customer

    Admin --> UC_Login
    Admin --> UC_POS
    Admin --> UC_Invoice
    Admin --> UC_Customer
    Admin --> UC_Product
    Admin --> UC_Category
    Admin --> UC_Staff
    Admin --> UC_Report
```

---

## 4. Thiết kế Cơ sở dữ liệu (ERD)

### Các thực thể chính:
1. `VaiTro` (MaVaiTro, TenVaiTro, MoTa)
2. `NguoiDung` (MaNguoiDung, TenDangNhap, MatKhau, HoTen, Email, SoDienThoai, MaVaiTro, TrangThai, NgayTao)
3. `DanhMuc` (MaDanhMuc, TenDanhMuc, MoTa, TrangThai)
4. `ThuongHieu` (MaThuongHieu, TenThuongHieu, MoTa)
5. `SanPham` (MaSanPham, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa, TrangThai)
6. `BienTheSanPham` (MaBienThe, MaSanPham, KichThuoc, MauSac, SoLuongTon, Barcode)
7. `KhachHang` (MaKhachHang, HoTen, SoDienThoai, Email, DiaChi, DiemTichLuy, NgayTao)
8. `HoaDon` (MaHoaDon, SoHoaDon, MaNguoiDung, MaKhachHang, NgayTao, TongTienHang, GiamGia, TongThanhToan, PhuongThucThanhToan, TrangThai, GhiChu)
9. `ChiTietHoaDon` (MaChiTiet, MaHoaDon, MaBienThe, SoLuong, DonGia, ThanhTien)

```mermaid
erDiagram
    VAITRO ||--o{ NGUOIDUNG : "chứa"
    DANHMUC ||--o{ SANPHAM : "phân loại"
    THUONGHIEU ||--o{ SANPHAM : "sản xuất"
    SANPHAM ||--o{ BIENTHESANPHAM : "có các kích cỡ/màu"
    NGUOIDUNG ||--o{ HOADON : "lập hóa đơn"
    KHACHHANG ||--o{ HOADON : "mua hàng"
    HOADON ||--o{ CHITIETHOADON : "chứa các mục"
    BIENTHESANPHAM ||--o{ CHITIETHOADON : "được bán"
```

---
*Tài liệu đặc tả G1 hoàn chỉnh được dùng làm căn cứ triển khai cho các mục tiêu G2 - G8 tiếp theo.*
