# 🛍️ ShopViet — Hệ thống Quản lý & Bán hàng Cửa hàng Quần áo

![.NET 8](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-8%20MVC-1D3E8A)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20(9%20Tables)-CC2927?logo=microsoftsqlserver&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit%20Tests-5%2F5%20PASS-16A34A)
![Course](https://img.shields.io/badge/FPT%20Polytechnic-D%E1%BB%B1%20%C3%A1n%20.NET%201-F97316)

> **Đồ án môn học Dự án .NET 1 — Tháng 12 năm 2026**  
> Hệ thống hợp nhất giữa **Cổng bán hàng trực tuyến (Storefront `/Shop`)** và **Kênh Người Bán / POS (`/Home`, `/BanHang`, `/SanPham`, `/HoaDon`, `/ThongKe`)** dùng chung cơ sở dữ liệu **Microsoft SQL Server**.

---

## 👥 Thành viên nhóm thực hiện (3 thành viên)

| STT | Họ và tên | Vai trò | Nhiệm vụ chính | Tài khoản Demo |
| :-: | :--- | :--- | :--- | :--- |
| 1 | **Nguyễn Bá Hoàng Tân** | **Trưởng nhóm** | Điều phối dự án, Quản lý Kho, Sản phẩm, Danh mục & Cảnh báo tồn kho | `kho_anh` / `123456` *(Thủ kho)* |
| 2 | **Mai Anh Tuấn** | Thành viên | Kiến trúc 3 tầng, Backend ASP.NET Core 8, Storefront & Quản trị | `admin` / `admin123` *(Quản trị viên)* |
| 3 | **Bùi Kiến Quốc** | Thành viên | Bán hàng POS, Quản lý Hóa đơn, Đổi Size/Màu & Kiểm thử | `nhanvien` / `123456` *(Nhân viên)* |

> *Ghi chú: Tài khoản `khach_nam` / `123456` (**Nguyễn Hữu Dương**) chỉ là tài khoản **Khách hàng Demo** dùng để trình diễn luồng mua sắm trên Storefront.*

---

## ✨ Tính năng nổi bật

### 🛒 Phân hệ Khách hàng — Storefront (`/Shop`)
- **Giao diện thời trang Be – Nâu – Trắng** gọn gàng, phân trang **18 sản phẩm/trang**, 7 nhóm danh mục & 6 thương hiệu chính hãng (`Coolmate`, `Uniqlo`, `Zara`, `Routine`, `Elise`, `H&M`).
- **Lịch Flash Sale 3 khung giờ** với phần trăm giảm giá hợp lý, không trùng lặp; hỗ trợ mã khuyến mãi `FREESHIP50`, `SHOPVIET20`.
- **Giỏ hàng Đồng bộ (`DongBoGioHangHopLeAsync`)**: Tự động loại bỏ sản phẩm ngừng kinh doanh hoặc hết tồn kho trước khi hiển thị và thanh toán.
- **Đổi Size & Đổi Màu 2 chiều**: Tách riêng hoàn toàn **Size Áo/Váy (`S, M, L, XL`)** và **Size Quần (`29, 30, 31, 32`)**, cho phép đổi đồng thời màu sắc; khi Admin duyệt sẽ tự hoàn kho cũ, trừ kho mới và cập nhật `ChiTietHoaDon`.
- **Trợ lý Chat thông minh (`/Shop/TroLyChat`)**: Gợi ý sản phẩm thật từ SQL Server, tư vấn Size theo cân nặng và **lọc từ ngữ thô tục tiếng Việt/Anh**.
- **Chuông Thông báo 2 chiều trên mọi trang**: Nhận ngay thông báo khi đơn được duyệt, đổi Size hoặc bị hủy.

### 🏪 Phân hệ Quản trị — Kênh Người Bán (`/Home`, `/BanHang`, `/SanPham`, `/HoaDon`, `/ThongKe`)
- **Bán hàng tại quầy (POS)** (`/BanHang`) chọn nhanh biến thể Size/Màu, chiết khấu và **In hóa đơn** (`/HoaDon/InHoaDon`).
- **Xóa mềm Sản phẩm (`SanPhamDAL.XoaHoacNgungBanAsync`)**: Sản phẩm chưa bán sẽ xóa cứng; sản phẩm đã có hóa đơn tự chuyển `TrangThai = false` để bảo toàn 100% doanh thu lịch sử, ẩn khỏi Shop/POS/Cảnh báo tồn kho và hiện Modal **“Sản phẩm không tồn tại”** khi khách bấm Mua lại/Đổi Size.
- **Phân quyền RBAC 4 vai trò** qua Cookie Authentication (`ShopVietCookie`) + header `NoStore` chống cache sau đăng xuất.
- **Cảnh báo Tồn kho** (`/ThongKe/CanhBaoTonKho`) & **Thống kê Doanh thu + Xuất Báo cáo Excel** (`/ThongKe`).

---

## 🖼️ Giao diện & Sơ đồ thực tế

| Trang chủ Storefront (`/Shop`) | Chi tiết Hóa đơn & Duyệt Đổi Size (`/HoaDon/ChiTiet`) |
| :---: | :---: |
| ![Storefront](docs/preview/shop_home.png) | ![Admin Order](docs/preview/admin_order_exchange.png) |

| Modal “Sản phẩm không tồn tại” (Xóa mềm) | Sơ đồ ERD — 9 Bảng SQL Server |
| :---: | :---: |
| ![Soft Delete Modal](docs/preview/soft_delete_modal.jpg) | ![ERD](docs/preview/erd_9_tables.png) |

---

## 📂 Cấu trúc Repository

```text
git2/
├── README.md                                        # Giới thiệu tổng quan dự án
├── ARCHITECTURE.md                                  # Tài liệu kiến trúc 3 tầng & luồng nghiệp vụ
├── STACK.md                                         # Chi tiết Technical Stack .NET 8
├── docs/preview/                                    # Ảnh xem trước giao diện & ERD
├── LAB6/  ·  LAB7/  ·  LAB8/                        # Các bài Lab thực hành trong môn học
└── bài cuối môn/
    ├── MauTaiLieuHoanChinh_ShopViet.docx            # Báo cáo Word hoàn chỉnh (52 hình, 83 bảng)
    └── asm/
        ├── Assignment.pdf                           # Đề Assignment Dự án .NET 1
        ├── database/QLCuaHangQuanAo.sql             # Script khởi tạo 9 bảng SQL Server & dữ liệu mẫu
        ├── docs/                                    # Tài liệu đặc tả G1–G8 & bản sao báo cáo
        └── src/
            ├── QLCuaHangQuanAo.Models/              # 9 Entity classes & ViewModels
            ├── QLCuaHangQuanAo.DAL/                 # DbContext, DatabaseHelper, 6 lớp DAL & Seeder
            ├── QLCuaHangQuanAo.Web/                 # 10 MVC Controllers, SizeExchangeStore & Razor Views
            └── QLCuaHangQuanAo.Tests/               # 5/5 Unit Test xUnit PASS
```

- 📄 **Báo cáo Word đầy đủ:** `bài cuối môn/MauTaiLieuHoanChinh_ShopViet.docx`
- 🎨 **Slide thuyết trình Canva (14 slide):** [Xem trình chiếu Canva](https://www.canva.com/d/NHhRJujvp0MlLkC)

---

## 🚀 Hướng dẫn Cài đặt & Chạy dự án

1. **Khởi tạo cơ sở dữ liệu:** Mở SQL Server Management Studio (SSMS) và chạy script `bài cuối môn/asm/database/QLCuaHangQuanAo.sql`.
2. **Kiểm tra chuỗi kết nối:** Cập nhật `ConnectionStrings` trong `bài cuối môn/asm/src/QLCuaHangQuanAo.Web/appsettings.json` nếu tên máy chủ SQL khác.
3. **Chạy Unit Test tự động (xUnit):**
   ```bash
   dotnet test "bài cuối môn/asm/src/QLCuaHangQuanAo.Tests/QLCuaHangQuanAo.Tests.csproj"
   ```
   *Kết quả kỳ vọng: `Passed: 5, Failed: 0, Total: 5`.*
4. **Khởi chạy Website:**
   ```bash
   dotnet run --project "bài cuối môn/asm/src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj"
   ```
