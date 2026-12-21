# ShopViet — Hệ thống Quản lý & Bán hàng Cửa hàng Quần áo

![.NET 8](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-8%20MVC-1D3E8A)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20(9%20Tables)-CC2927?logo=microsoftsqlserver&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit%20Tests-5%2F5%20PASS-16A34A)
![Chat AI](https://img.shields.io/badge/Chat%20Assistant-VI%20%2F%20EN-0EA5E9)
![Course](https://img.shields.io/badge/FPT%20Polytechnic-D%E1%BB%B1%20%C3%A1n%20.NET%201-F97316)

> **Đồ án môn học Dự án .NET 1 — Tháng 12 năm 2026**  
> **Bản triển khai cloud (nhánh `online`):** `https://shopviet-online.onrender.com` *(Render Docker Singapore + Neon PostgreSQL)*  
> Hệ thống hợp nhất giữa **Cổng bán hàng trực tuyến (Storefront `/Shop`)** và **Kênh Người Bán / POS (`/Home`, `/BanHang`, `/SanPham`, `/HoaDon`, `/ThongKe`)** dùng chung cơ sở dữ liệu quan hệ.

---

## Mục lục

- [0. Phân biệt các nhánh Git (`main` và `online`)](#0-phân-biệt-các-nhánh-git-main-và-online)
- [1. Thành viên nhóm & Phân công](#1-thành-viên-nhóm--phân-công)
- [2. Vì sao chọn .NET 8 + ASP.NET Core MVC](#2-vì-sao-chọn-net-8--aspnet-core-mvc)
- [3. Tính năng chính theo vai trò](#3-tính-năng-chính-theo-vai-trò)
- [4. Công nghệ & Kiến trúc hệ thống](#4-công-nghệ--kiến-trúc-hệ-thống)
- [5. Cấu trúc thư mục](#5-cấu-trúc-thư-mục)
- [6. Yêu cầu môi trường](#6-yêu-cầu-môi-trường)
- [7. Hướng dẫn cài đặt & chạy local (nhánh `main`)](#7-hướng-dẫn-cài-đặt--chạy-local-nhánh-main)
- [8. Cấu hình kết nối CSDL & Phiên làm việc](#8-cấu-hình-kết-nối-csdl--phiên-làm-việc)
- [9. Tài khoản demo & Lưu ý bảo mật](#9-tài-khoản-demo--lưu-ý-bảo-mật)
- [10. Các nhóm Route & Endpoint chính](#10-các-nhóm-route--endpoint-chính)
- [11. Build, Kiểm thử & Hiệu năng](#11-build-kiểm-thử--hiệu-năng)
- [12. Tài liệu, Giao diện & Sơ đồ kèm theo](#12-tài-liệu-giao-diện--sơ-đồ-kèm-theo)

---

## 0. Phân biệt các nhánh Git (`main` và `online`)

Kho mã nguồn này duy trì **2 nhánh tách biệt** cho hai môi trường triển khai khác nhau:

| Nhánh | Cơ sở dữ liệu | Môi trường | Mục đích & điểm chính |
| :--- | :--- | :--- | :--- |
| **`main`** *(mặc định)* | **Microsoft SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`) | Chạy local (Windows / Visual Studio 2022) | Bản nộp bài chính thức, đầy đủ báo cáo Word, script SQL và bài Lab |
| **`online`** | **PostgreSQL (Neon Serverless)** (`Npgsql.EntityFrameworkCore.PostgreSQL`) | Cloud (**Docker + Render Singapore**) | Bản triển khai công khai kèm `Dockerfile`, `render.yaml`, `/health`, tự khởi tạo 9 bảng + dữ liệu mẫu và **4 nút Đăng nhập nhanh 1 chạm** — xem hướng dẫn tại [`DEPLOY-RENDER-NEON.md`](https://github.com/tuanmatb023500-netizen/git2/blob/online/DEPLOY-RENDER-NEON.md) |

---

## 1. Thành viên nhóm & Phân công

| STT | Họ và tên | Vai trò | Nhiệm vụ chính | Tài khoản Demo | Đóng góp | Tiến độ |
| :-: | :--- | :--- | :--- | :--- | :-: | :-: |
| 1 | **Nguyễn Bá Hoàng Tân** | **Trưởng nhóm** | Phân tích yêu cầu, thiết kế sơ đồ UML (Use Case, Activity, Sequence, Class, ERD 9 bảng), viết báo cáo kỹ thuật và thiết kế slide thuyết trình. | `kho_anh` / `123456` *(Thủ kho)* | **33%** | **100%** |
| 2 | **Mai Anh Tuấn** | Thành viên | Code chính hệ thống (Backend ASP.NET Core 8, CSDL, Bảo mật RBAC), xây dựng giao diện Storefront, tối ưu hiệu năng và triển khai Cloud (Render + Neon). | `admin` / `admin123` *(Quản trị viên)* | **34%** | **100%** |
| 3 | **Bùi Kiến Quốc** | Thành viên | Code chính phân hệ Bán hàng POS, quản lý Hóa đơn, luồng Đổi Size/Màu, Chuông thông báo và kiểm thử hệ thống (xUnit & E2E). | `nhanvien` / `123456` *(Nhân viên)* | **33%** | **100%** |

> *Lưu ý: Tài khoản `khach_nam` / `123456` (**Nguyễn Hữu Dương**) là tài khoản **Khách hàng Demo** dùng để kiểm thử luồng mua sắm, không phải thành viên nhóm.*

---

## 2. Vì sao chọn .NET 8 + ASP.NET Core MVC

- **Hiệu năng cao & ổn định lâu dài (LTS):** .NET 8 hỗ trợ dài hạn, xử lý truy vấn đồng thời tốt, kết hợp `IMemoryCache` và EF Core 8 `AsNoTracking().AsSplitQuery()` giúp thời gian phản hồi danh mục chỉ còn `5–31 ms`.
- **Server-Side Rendering chuẩn SEO & bảo mật sẵn có:** Razor Views tích hợp Anti-Forgery Token (`[ValidateAntiForgeryToken]`), Cookie Authentication và phân quyền `[Authorize(Roles = "...")]` ngay trong pipeline ASP.NET Core.
- **Kết hợp linh hoạt EF Core 8 và ADO.NET Transaction:** Dùng EF Core cho truy vấn CRUD nhanh gọn, kết hợp Transaction nguyên tử cho nghiệp vụ tạo hóa đơn, trừ/hoàn tồn kho và duyệt đổi Size/Màu.

---

## 3. Tính năng chính theo vai trò

### Khách vãng lai (Chưa đăng nhập)
- Duyệt 8 danh mục thời trang (161 sản phẩm), tìm kiếm theo từ khóa, lọc theo thương hiệu, khoảng giá và **lọc theo 6 màu chuẩn (`Đen, Trắng, Be, Xanh Navy, Xám, Nâu`)**.
- Xem chi tiết sản phẩm, đổi ảnh theo từng màu, xem đánh giá riêng của từng sản phẩm và chat với **Trợ lý thời trang Song ngữ Việt – Anh (`VI / EN`)**.
- **Khóa đặt hàng:** Không thể thêm giỏ hàng, thanh toán, xem đơn mua hoặc gửi đánh giá trước khi đăng nhập.

### Khách hàng thành viên (`KhachHang`)
- Thêm sản phẩm vào giỏ hàng, áp mã ưu đãi (`SHOPVIET20`, `FREESHIP50`), thanh toán COD hoặc VietQR MB Bank (có cơ chế đồng bộ giá/tồn kho từ CSDL và chống bấm đúp đặt hàng).
- Theo dõi lịch sử đơn mua (`/Shop/DonMua`), hủy đơn khi đang *Chờ xác nhận*, gửi yêu cầu **Đổi Size & Đổi Màu** (tách riêng Size Áo `S–XL` và Size Quần `29–32`), nhận thông báo 2 chiều ở biểu tượng chuông trên mọi trang và cập nhật hồ sơ cá nhân (`/Shop/HoSo`).

### Nhân viên bán hàng (`NhanVien`)
- Bán hàng tại quầy POS (`/BanHang`): quét mã vạch `[F2]`, chọn biến thể `Size - Màu (Còn tồn)`, chiết khấu an toàn và in hóa đơn (`/HoaDon/InHoaDon`).
- Quản lý danh sách hóa đơn (`/HoaDon`), xác nhận / cập nhật trạng thái giao hàng, quản lý thông tin khách hàng (`/KhachHang`).

### Thủ kho (`QuanLyKho`)
- Quản lý sản phẩm & biến thể Size/Màu (`/SanPham`), danh mục & thương hiệu (`/DanhMuc`), xuất Excel danh sách hàng hóa.
- Theo dõi cảnh báo tồn kho (`/ThongKe/CanhBaoTonKho`), nhập kho nhanh và thực hiện xóa mềm sản phẩm đã có hóa đơn (`SanPhamDAL.XoaHoacNgungBanAsync`).

### Quản trị viên (`Admin`)
- Toàn quyền quản trị hệ thống: Dashboard tổng quan (`/Home`), quản lý tài khoản nhân viên (`/NhanVien`), duyệt/từ chối yêu cầu Đổi Size/Màu, thống kê doanh thu & xuất báo cáo Excel (`/ThongKe`).

---

## 4. Công nghệ & Kiến trúc hệ thống

```mermaid
flowchart LR
    U["Khách hàng / Quản trị viên<br/>(Trình duyệt Web)"] --> W["QLCuaHangQuanAo.Web<br/>(ASP.NET Core 8 MVC, Razor, IMemoryCache)"]
    W --> D["QLCuaHangQuanAo.DAL<br/>(EF Core 8 AsSplitQuery + ADO.NET Transaction)"]
    W --> M["QLCuaHangQuanAo.Models<br/>(9 Entities & ViewModels)"]
    D --> M
    D --> DB[("Microsoft SQL Server<br/>(9 Bảng chuẩn hóa)")]
    T["QLCuaHangQuanAo.Tests<br/>(xUnit 5/5 PASS)"] --> D
```

- **Backend:** ASP.NET Core 8 MVC, Entity Framework Core 8, ADO.NET, `IMemoryCache`, `System.Text.Json`.
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons, Vanilla JS (fetch API, `sessionStorage`, `localStorage`).
- **Database:** Microsoft SQL Server (9 bảng: `VaiTro`, `NguoiDung`, `KhachHang`, `DanhMuc`, `ThuongHieu`, `SanPham`, `BienTheSanPham`, `HoaDon`, `ChiTietHoaDon`).
- **Testing:** xUnit (`QLCuaHangQuanAo.Tests`).

---

## 5. Cấu trúc thư mục

```text
git2/
├── README.md                                        # Tài liệu giới thiệu & hướng dẫn chính
├── ARCHITECTURE.md                                  # Đặc tả kiến trúc 3 tầng & luồng nghiệp vụ
├── STACK.md                                         # Chi tiết Technical Stack .NET 8
├── docs/preview/                                    # Ảnh chụp giao diện thực tế & sơ đồ ERD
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

## 6. Yêu cầu môi trường

- **.NET SDK:** `8.0` trở lên (`dotnet --version`).
- **CSDL:** Microsoft SQL Server 2019 / 2022 hoặc SQL Server Express (`localhost` / `.`).
- **IDE khuyến nghị:** Visual Studio 2022 (workload *ASP.NET and web development*) hoặc VS Code + C# Dev Kit.

---

## 7. Hướng dẫn cài đặt & chạy local (nhánh `main`)

1. **Clone mã nguồn:**
   ```bash
   git clone https://github.com/tuanmatb023500-netizen/git2.git
   cd git2
   ```
2. **Khởi tạo cơ sở dữ liệu:** Mở SQL Server Management Studio (SSMS) và chạy file `bài cuối môn/asm/database/QLCuaHangQuanAo.sql`.
3. **Chạy ứng dụng:**
   ```bash
   dotnet run --project "bài cuối môn/asm/src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj"
   ```
4. **Truy cập trên trình duyệt:**
   - Cổng mua sắm khách hàng: `https://localhost:7156/Shop`
   - Trang đăng nhập: `https://localhost:7156/Auth/Login`

---

## 8. Cấu hình kết nối CSDL & Phiên làm việc

- Chuỗi kết nối được cấu hình trong `bài cuối môn/asm/src/QLCuaHangQuanAo.Web/appsettings.json` (`ConnectionStrings:DefaultConnection`).
- **Cookie Authentication:** `QLCuaHangQuanAo.AuthCookie`, `HttpOnly = true`, `SameSite = Lax`, hết hạn sau 8 giờ (`SlidingExpiration = true`).
- **Session & Cache:** `AddSession` (60 phút) lưu giỏ hàng riêng theo phiên; `AddMemoryCache` cache danh mục/sản phẩm 25–60 giây giúp tăng tốc tải trang.

---

## 9. Tài khoản demo & Lưu ý bảo mật

| Vai trò | Tên đăng nhập | Mật khẩu | Trang đích sau đăng nhập |
| :--- | :--- | :--- | :--- |
| Quản trị viên (`Admin`) | `admin` | `admin123` | `/Home` |
| Nhân viên (`NhanVien`) | `nhanvien` | `123456` | `/BanHang` |
| Thủ kho (`QuanLyKho`) | `kho_anh` | `123456` | `/SanPham` |
| Khách hàng Demo (`KhachHang`) | `khach_nam` | `123456` | `/Shop` |

**Các lớp bảo vệ đã cài đặt & kiểm thử:**
- **Chặt chẽ RBAC:** Tài khoản `KhachHang` bị từ chối (`302 -> /Auth/AccessDenied`) trên toàn bộ 6 phân hệ quản trị (`/Home`, `/SanPham`, `/DanhMuc`, `/BanHang`, `/HoaDon`, `/NhanVien`, `/ThongKe`).
- **Chống IDOR:** `DatHangThanhCong`, `HuyDonMua`, `YeuCauDoiSize` kiểm tra quyền sở hữu đơn hàng (`CoQuyenXemDonHang`).
- **Chống gian lận POS & Checkout:** Chặn số lượng âm (`soLuong <= 0`), giới hạn chiết khấu `Math.Clamp(GiamGia, 0, tongTienHang)`, đồng bộ lại giá bán & tồn kho từ SQL Server trước khi tạo hóa đơn, khóa nút đặt hàng chống bấm đúp.
- **Xử lý lỗi thân thiện:** Trang báo lỗi 404 chuẩn thương hiệu tại `/Home/NotFoundPage`.

---

## 10. Các nhóm Route & Endpoint chính

| Nhóm chức năng | Route tiêu biểu | Quyền truy cập |
| :--- | :--- | :--- |
| Storefront & Lọc màu | `GET /Shop`, `/Shop?mauSac=...`, `/Shop/ChiTiet/{id}` | Công khai (Guest & Member) |
| Giỏ hàng & Thanh toán | `POST /Shop/ThemVaoGio`, `GET /Shop/GioHang`, `GET/POST /Shop/ThanhToan` | Đã đăng nhập |
| Đơn mua & Đổi Size/Màu | `GET /Shop/DonMua`, `POST /Shop/HuyDonMua`, `POST /Shop/YeuCauDoiSize` | Chính chủ đơn hàng |
| Trợ lý Chat Song ngữ | `POST /Shop/TroLyChat` *(hỗ trợ `lang=vi\|en` & tự nhận diện)* | Công khai |
| Bán hàng tại quầy (POS) | `GET /BanHang`, `POST /BanHang/ThemVaoGioHang`, `POST /BanHang/ThanhToan` | `Admin`, `NhanVien` |
| Sản phẩm & Kho | `GET /SanPham`, `POST /SanPham/TaoMoi`, `POST /SanPham/Xoa` | `Admin`, `QuanLyKho` *(xem: +`NhanVien`)* |
| Hóa đơn & Thống kê | `GET /HoaDon`, `POST /HoaDon/XuLyDoiSize`, `GET /ThongKe`, `GET /ThongKe/CanhBaoTonKho` | `Admin`, `NhanVien`, `QuanLyKho` |
| Thông báo thời gian thực | `GET /ThongBao/DanhSach`, `POST /ThongBao/DanhDauDaDoc` | Đã đăng nhập |

---

## 11. Build, Kiểm thử & Hiệu năng

```bash
dotnet build "bài cuối môn/asm/src/QLCuaHangQuanAo.Web/QLCuaHangQuanAo.Web.csproj"
dotnet test  "bài cuối môn/asm/src/QLCuaHangQuanAo.Tests/QLCuaHangQuanAo.Tests.csproj"
```

- **Kết quả Build:** `0 Error(s)`
- **Kết quả Unit Test (xUnit):** `Passed: 5, Failed: 0, Skipped: 0, Total: 5`

| Kịch bản đo tốc độ thực tế | Thời gian phản hồi | Trạng thái |
| :--- | :---: | :---: |
| Tải lần đầu Trang chủ (`/Shop` — cold cache) | `443.1 ms` | `200 OK` |
| Bấm Danh mục Quần Jean (`/Shop?maDanhMuc=3`) | `31.4 ms` | `200 OK` |
| Bấm Danh mục Quần Nỉ (`/Shop?maDanhMuc=8`) | `4.7 ms` | `200 OK` |
| Lọc sản phẩm theo màu (`/Shop?mauSac=Đen`) | `6.5 ms` | `200 OK` |
| Trợ lý Chat tìm sản phẩm từ SQL Server | `48.2 ms` | `200 OK` |

---

## 12. Tài liệu, Giao diện & Sơ đồ kèm theo

- **Báo cáo Word hoàn chỉnh (53 hình, 83 bảng):** [`bài cuối môn/MauTaiLieuHoanChinh_ShopViet.docx`](bài%20cuối%20môn/MauTaiLieuHoanChinh_ShopViet.docx)
- **Tài liệu Kiến trúc hệ thống:** [`ARCHITECTURE.md`](ARCHITECTURE.md)
- **Chi tiết Technical Stack:** [`STACK.md`](STACK.md)
- **Slide thuyết trình Canva (14 slide):** [Xem trình chiếu Canva](https://www.canva.com/d/NHhRJujvp0MlLkC)

| Trang chủ Storefront (`/Shop`) | Chi tiết Sản phẩm (`/Shop/ChiTiet`) |
| :---: | :---: |
| ![Storefront](docs/preview/v2_home_8cat.png) | ![Product Detail](docs/preview/v2_detail_model.png) |
| **Quản trị Hóa đơn & Đổi Size (`/HoaDon`)** | **Sơ đồ ERD — 9 Bảng SQL Server** |
| ![Admin Order](docs/preview/admin_order_exchange.png) | ![ERD](docs/preview/erd_9_tables.png) |
