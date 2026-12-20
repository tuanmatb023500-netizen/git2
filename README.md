# 🛍️ ShopViet — Hệ thống Quản lý & Bán hàng Cửa hàng Quần áo

![.NET 8](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-8%20MVC-1D3E8A)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20(9%20Tables)-CC2927?logo=microsoftsqlserver&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit%20Tests-5%2F5%20PASS-16A34A)
![Chat AI](https://img.shields.io/badge/Concierge%20Chat-Song%20ng%E1%BB%AF%20VI%20%2F%20EN-0EA5E9)
![Speed](https://img.shields.io/badge/Catalog%20Response-5--31ms-10B981)
![Course](https://img.shields.io/badge/FPT%20Polytechnic-D%E1%BB%B1%20%C3%A1n%20.NET%201-F97316)

> **Đồ án môn học Dự án .NET 1 — Tháng 12 năm 2026**  
> Hệ thống hợp nhất giữa **Cổng bán hàng trực tuyến (Storefront `/Shop`)** và **Kênh Người Bán / POS (`/Home`, `/BanHang`, `/SanPham`, `/HoaDon`, `/ThongKe`)** trên nền tảng **ASP.NET Core 8 MVC + EF Core 8 + ADO.NET Transaction + Microsoft SQL Server**.

---

## 📑 Mục lục

1. [Thành viên nhóm thực hiện](#-thành-viên-nhóm-thực-hiện-3-thành-viên)
2. [Kiến trúc hệ thống 3 tầng](#-kiến-trúc-hệ-thống-3-tầng)
3. [Tính năng nổi bật](#-tính-năng-nổi-bật)
   - [Phân hệ Khách hàng — Storefront](#-phân-hệ-khách-hàng--storefront-shop)
   - [Phân hệ Quản trị — Kênh Người Bán](#-phân-hệ-quản-trị--kênh-người-bán-home-banhang-sanpham-hoadon-thongke)
   - [Bảo mật & Hiệu năng đã kiểm chứng](#-bảo-mật--hiệu-năng-đã-kiểm-chứng)
4. [Giao diện & Sơ đồ thực tế](#-giao-diện--sơ-đồ-thực-tế)
5. [Cấu trúc Repository](#-cấu-trúc-repository)
6. [Tài liệu & Trình chiếu](#-tài-liệu--trình-chiếu)
7. [Hướng dẫn Cài đặt & Chạy dự án](#-hướng-dẫn-cài-đặt--chạy-dự-án)

---

## 👥 Thành viên nhóm thực hiện (3 thành viên)

| STT | Họ và tên | Vai trò | Nhiệm vụ chính | Tài khoản Demo |
| :-: | :--- | :--- | :--- | :--- |
| 1 | **Nguyễn Bá Hoàng Tân** | **Trưởng nhóm** | Điều phối dự án, Quản lý Kho, Sản phẩm, Danh mục & Cảnh báo tồn kho | `kho_anh` / `123456` *(Thủ kho)* |
| 2 | **Mai Anh Tuấn** | Thành viên | Kiến trúc 3 tầng, Backend ASP.NET Core 8, Storefront, Chat Song ngữ & Bảo mật | `admin` / `admin123` *(Quản trị viên)* |
| 3 | **Bùi Kiến Quốc** | Thành viên | Bán hàng POS, Quản lý Hóa đơn, Đổi Size/Màu & Kiểm thử hệ thống | `nhanvien` / `123456` *(Nhân viên)* |

> *Ghi chú: Tài khoản `khach_nam` / `123456` (**Nguyễn Hữu Dương**) chỉ là tài khoản **Khách hàng Demo** dùng để trình diễn luồng mua sắm trên Storefront.*

---

## 🏗️ Kiến trúc hệ thống 3 tầng

```mermaid
flowchart LR
    U["Khách hàng / Quản trị viên<br/>(Trình duyệt Web)"] --> W["QLCuaHangQuanAo.Web<br/>(ASP.NET Core 8 MVC, Razor, IMemoryCache)"]
    W --> D["QLCuaHangQuanAo.DAL<br/>(EF Core 8 AsSplitQuery + ADO.NET Transaction)"]
    W --> M["QLCuaHangQuanAo.Models<br/>(9 Entities & ViewModels)"]
    D --> M
    D --> DB[("Microsoft SQL Server<br/>(9 Bảng chuẩn hóa)")]
    T["QLCuaHangQuanAo.Tests<br/>(xUnit 5/5 PASS)"] --> D
```

---

## ✨ Tính năng nổi bật

### 🛒 Phân hệ Khách hàng — Storefront (`/Shop`)
- **8 Danh mục thời trang (161 sản phẩm) & 6 Thương hiệu chính hãng** (`Coolmate`, `Uniqlo`, `Zara`, `Routine`, `Elise`, `H&M`), hiển thị 18 sản phẩm/trang gọn gàng theo phong cách Be – Nâu – Trắng tối giản.
- **Đủ 4 Size × 6 Màu chuẩn & Lọc theo màu sắc**:
  - Tách riêng hoàn toàn **Size Áo/Váy/Áo Khoác (`S, M, L, XL`)** và **Size Quần (`29, 30, 31, 32`)**, đủ **6 màu cơ bản (`Đen, Trắng, Be, Xanh Navy, Xám, Nâu`)**.
  - Khi lọc theo màu (VD: `/?mauSac=Nâu`), toàn bộ thẻ sản phẩm tự động hiển thị ảnh đúng màu đã chọn và mở trang chi tiết đúng màu đó.
  - Trang chi tiết tách riêng 2 hàng chọn **Màu Sắc** và **Kích Thước**, kèm dải 6 ảnh màu sắc nét giúp chuyển màu xem ảnh tức thì.
- **Đánh giá & Bình luận riêng cho từng sản phẩm**: Mỗi sản phẩm có bộ 2–5 đánh giá riêng theo mã sản phẩm và danh mục, yêu cầu đăng nhập khi gửi đánh giá mới.
- **Khóa đặt hàng khi chưa đăng nhập**: Khách vãng lai chỉ được xem sản phẩm; các thao tác Thêm giỏ hàng, Giỏ hàng, Thanh toán, Đơn mua đều tự động yêu cầu đăng nhập.
- **Trợ lý thời trang ShopViet Song ngữ Việt – Anh (`VI / EN`)**:
  - Tự động nhận diện Tiếng Việt / Tiếng Anh hoặc chuyển nhanh bằng nút **`EN / VI`** ngay trên header khung chat.
  - Gợi ý sản phẩm thật từ SQL Server (theo danh mục, màu sắc, ngân sách, phối đồ), tư vấn Size theo cân nặng, hiển thị **thẻ Voucher chép mã 1 chạm** (`SHOPVIET20`, `FREESHIP50`), lưu lịch sử xuyên trang và **lọc từ ngữ không phù hợp** cả 2 ngôn ngữ.
- **Giỏ hàng Đồng bộ, Đổi Size/Màu 2 chiều & Chuông Thông báo trên mọi trang**: Chống bấm đúp đặt hàng (`double-submit`), tự động đồng bộ lại giá & tồn kho từ SQL Server lúc thanh toán.

### 🏪 Phân hệ Quản trị — Kênh Người Bán (`/Home`, `/BanHang`, `/SanPham`, `/HoaDon`, `/ThongKe`)
- **Bán hàng tại quầy (POS)** (`/BanHang`): Quét mã vạch `[F2]`, chọn phân loại `Size - Màu (Còn tồn)` gọn nhẹ, chiết khấu an toàn, chống nhập số lượng âm / giảm giá âm, **In hóa đơn** (`/HoaDon/InHoaDon`).
- **Xóa mềm Sản phẩm (`SanPhamDAL.XoaHoacNgungBanAsync`)**: Bảo toàn 100% doanh thu lịch sử cho sản phẩm đã bán, ẩn khỏi Shop/POS và hiển thị Modal **“Sản phẩm không tồn tại”** khi khách bấm Mua lại/Đổi Size.
- **Cảnh báo Tồn kho** (`/ThongKe/CanhBaoTonKho`) & **Thống kê Doanh thu + Xuất Excel** (`/ThongKe`).

### 🔒 Bảo mật & ⚡ Hiệu năng đã kiểm chứng
- **Phân quyền RBAC 4 vai trò chặt chẽ** (`Admin`, `NhanVien`, `QuanLyKho`, `KhachHang`): Khách hàng bị chặn 100% (`302 -> /Auth/AccessDenied`) nếu cố truy cập bất kỳ trang quản trị nào (`/Home`, `/SanPham`, `/DanhMuc`, `/BanHang`, `/HoaDon`, `/NhanVien`, `/ThongKe`).
- **Chống IDOR**: Chỉ chính chủ đơn hàng hoặc nhân sự nội bộ mới có quyền xem `DatHangThanhCong`, hủy đơn hoặc gửi yêu cầu đổi Size/Màu.
- **Trang báo lỗi 404 chuẩn thương hiệu** (`/Home/NotFoundPage`).
- **Tối ưu hiệu năng truy vấn (`AsNoTracking().AsSplitQuery()` + `IMemoryCache`)**:

| Kịch bản kiểm thử tốc độ thực tế | Thời gian phản hồi | Trạng thái |
| :--- | :---: | :---: |
| Tải lần đầu Trang chủ (`/Shop` — cold cache) | `443.1 ms` | `200 OK` |
| Bấm Danh mục Quần Jean (`/Shop?maDanhMuc=3`) | `31.4 ms` | `200 OK` |
| Bấm Danh mục Quần Nỉ (`/Shop?maDanhMuc=8`) | `4.7 ms` | `200 OK` |
| Lọc sản phẩm theo màu (`/Shop?mauSac=Đen`) | `6.5 ms` | `200 OK` |
| Trợ lý Chat tìm sản phẩm từ SQL Server | `48.2 ms` | `200 OK` |

---

## 🖼️ Giao diện & Sơ đồ thực tế

| Trang chủ Storefront (`/Shop`) | Chi tiết Sản phẩm (`/Shop/ChiTiet`) |
| :---: | :---: |
| ![Storefront v2](docs/preview/v2_home_8cat.png) | ![Product Detail](docs/preview/v2_detail_model.png) |
| **Quản trị Hóa đơn & Đổi Size (`/HoaDon`)** | **Sơ đồ ERD — 9 Bảng SQL Server** |
| ![Admin Order](docs/preview/admin_order_exchange.png) | ![ERD](docs/preview/erd_9_tables.png) |

---

## 📂 Cấu trúc Repository

```text
git2/
├── README.md                                        # Giới thiệu tổng quan dự án
├── ARCHITECTURE.md                                  # Tài liệu kiến trúc 3 tầng & luồng nghiệp vụ
├── STACK.md                                         # Chi tiết Technical Stack .NET 8
├── docs/preview/                                    # Bộ ảnh chụp giao diện thực tế & ERD
├── LAB6/  ·  LAB7/  ·  LAB8/                        # Các bài Lab thực hành trong môn học
└── bài cuối môn/
    ├── MauTaiLieuHoanChinh_ShopViet.docx            # Báo cáo Word hoàn chỉnh (53 hình, 83 bảng)
    └── asm/
        ├── Assignment.pdf                           # Đề Assignment Dự án .NET 1
        ├── database/QLCuaHangQuanAo.sql             # Script khởi tạo 9 bảng SQL Server & dữ liệu mẫu
        ├── docs/                                    # Tài liệu đặc tả G1–G8 & bản sao báo cáo Word
        └── src/
            ├── QLCuaHangQuanAo.Models/              # 9 Entity classes & ViewModels
            ├── QLCuaHangQuanAo.DAL/                 # DbContext, DatabaseHelper, 6 lớp DAL & Seeder
            ├── QLCuaHangQuanAo.Web/                 # 10 MVC Controllers, SizeExchangeStore & Razor Views
            └── QLCuaHangQuanAo.Tests/               # 5/5 Unit Test xUnit PASS
```

---

## 📚 Tài liệu & Trình chiếu

- 📄 **Báo cáo Word đầy đủ (53 hình, 83 bảng):** [`bài cuối môn/MauTaiLieuHoanChinh_ShopViet.docx`](bài%20cuối%20môn/MauTaiLieuHoanChinh_ShopViet.docx)
- 🏛️ **Tài liệu Kiến trúc hệ thống:** [`ARCHITECTURE.md`](ARCHITECTURE.md)
- ⚙️ **Chi tiết Technical Stack:** [`STACK.md`](STACK.md)
- 🎨 **Slide thuyết trình Canva (14 slide):** [Xem trình chiếu Canva](https://www.canva.com/d/NHhRJujvp0MlLkC)

---

## 🚀 Hướng dẫn Cài đặt & Chạy dự án

1. **Khởi tạo cơ sở dữ liệu:** Mở SQL Server Management Studio (SSMS) và chạy script `bài cuối môn/asm/database/QLCuaHangQuanAo.sql`.
2. **Kiểm tra chuỗi kết nối:** Cập nhật `ConnectionStrings` trong `bài cuối môn/asm/src/QLCuaHangQuanAo.Web/appsettings.json` nếu tên máy chủ SQL khác.
3. **Chạy Unit Test tự động (xUnit):**
   ```bash
   dotnet test "bài cuối môn/asm/src/QLCuaHangQuanAo.Tests/QLCuaHangQuanAo.Tests.csproj"
   ```
   *Kết quả kiểm thử thực tế: `Passed: 5, Failed: 0, Skipped: 0, Total: 5`.*
4. **Khởi chạy Website:**
   ```bash
   dotnet run --project "bài cuối môn/asm/src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj"
   ```
