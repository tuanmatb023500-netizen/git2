# BÁO CÁO ĐỒ ÁN MÔN HỌC (ASSIGNMENT .NET MVC)
# HỆ THỐNG QUẢN LÝ BÁN HÀNG CỬA HÀNG QUẦN ÁO — SHOPVIET

> **Tên hệ thống:** ShopViet — Phần mềm Quản lý Bán hàng Shop Quần Áo  
> **Công nghệ sử dụng:** ASP.NET Core 8 MVC (LTS), Entity Framework Core 8, ADO.NET, Microsoft SQL Server, Bootstrap 5, Chart.js, xUnit, Docker  
> **Phạm vi hoàn thành:** Đầy đủ 8 mục tiêu **G1 &rarr; G8** và 4 hạng mục bàn giao **N1 &rarr; N4**

---

## MỤC LỤC
1. [Chương 1 (G1): Phân tích và Đặc tả chức năng hệ thống](#chương-1-g1-phân-tích-và-đặc-tả-chức-năng-hệ-thống)
2. [Chương 2 (G2): Thiết kế và Tổ chức dự án theo mô hình MVC](#chương-2-g2-thiết-kế-và-tổ-chức-dự-án-theo-mô-hình-mvc)
3. [Chương 3 (G3): Thiết kế Cơ sở dữ liệu & Lớp DAL kết nối SQL Server](#chương-3-g3-thiết-kế-cơ-sở-dữ-liệu--lớp-dal-kết-nối-sql-server)
4. [Chương 4 (G4): Xử lý Đăng nhập và Phân quyền hệ thống](#chương-4-g4-xử-lý-đăng-nhập-và-phân-quyền-hệ-thống)
5. [Chương 5 (G5): Nghiệp vụ Quản lý Bán hàng tại quầy (POS)](#chương-5-g5-nghiệp-vụ-quản-lý-bán-hàng-tại-quầy-pos)
6. [Chương 6 (G6): Quản lý Danh mục, Thương hiệu & 70 Sản phẩm Thời trang](#chương-6-g6-quản-lý-danh-mục-thương-hiệu--70-sản-phẩm-thời-trang)
7. [Chương 7 (G7): Thống kê Doanh thu, Cảnh báo kho & Các chức năng mở rộng](#chương-7-g7-thống-kê-doanh-thu-cảnh-báo-kho--các-chức-năng-mở-rộng)
8. [Chương 8 (G8): Kiểm thử tự động (xUnit) & Hướng dẫn Triển khai VPS](#chương-8-g8-kiểm-thử-tự-động-xunit--hướng-dẫn-triển-khai-vps)

---

## CHƯƠNG 1 (G1): PHÂN TÍCH VÀ ĐẶC TẢ CHỨC NĂNG HỆ THỐNG

### 1.1. Đặt vấn đề và Mục tiêu đề tài
Trong hoạt động kinh doanh bán lẻ thời trang, mỗi mẫu quần áo thường có nhiều biến thể về **kích thước (Size S, M, L, XL, 29–32)** và **màu sắc**, dẫn đến việc quản lý thủ công bằng sổ sách hoặc Excel dễ gây sai lệch tồn kho, chậm trễ khi thanh toán giờ cao điểm và khó theo dõi doanh thu thực tế.

Hệ thống **ShopViet** được xây dựng nhằm giải quyết triệt để các bài toán trên với các mục tiêu:
- Tự động hóa quy trình bán hàng tại quầy (POS), tính tiền, chiết khấu, hỗ trợ **Tiền mặt & VietQR** và in hóa đơn.
- Kiểm soát chính xác tồn kho đến từng biến thể **Size / Màu / Barcode**, tự động trừ kho an toàn bằng **Database Transaction**.
- Phân quyền chặt chẽ cho 3 nhóm người dùng nội bộ: **Chủ shop (Admin)**, **Thu ngân bán hàng (NhanVien)** và **Quản lý kho (QuanLyKho)**.
- Cung cấp hệ thống báo cáo doanh thu, top hàng bán chạy, cảnh báo sắp hết hàng và xuất file Excel (`.CSV`).

### 1.2. Đặc tả các phân hệ chức năng chính
| STT | Phân hệ chức năng | Mô tả nghiệp vụ chi tiết |
|:---:|:---|:---|
| 1 | **Trang giới thiệu (Landing)** | Giới thiệu 5 nhóm tính năng cốt lõi của ShopViet, quy trình POS 4 bước, biểu đồ minh họa và thông tin liên hệ. |
| 2 | **Xác thực & Phân quyền** | Đăng nhập/Đăng xuất bằng Cookie Authentication, ghi nhớ phiên, **đổi mật khẩu trực tiếp trên Navbar**, phân quyền 3 vai trò (`Admin`, `NhanVien`, `QuanLyKho`). |
| 3 | **Bán hàng tại quầy (POS)** | Tìm kiếm nhanh theo tên/mã SP, **quét mã vạch Barcode `[F2]`**, lọc 7 danh mục, chọn biến thể Size/Màu, áp chiết khấu (`-20k`, `-50k`, `-100k`), **tính tiền thừa trả khách**, hiển thị **VietQR trực tiếp**, phím tắt **`[F9]`** tự động trừ kho và in hóa đơn. |
| 4 | **Quản lý Hàng hóa & Kho** | CRUD 70 sản phẩm thời trang (7 danh mục &times; 10 SP), 70 ảnh thật, giá vốn/giá bán, biên lợi nhuận, CRUD biến thể Size/Màu/Barcode, in tem mã vạch, **xuất Excel kho hàng (`.CSV`)**, cảnh báo tồn kho & **nhập kho nhanh `+20` cái**. |
| 5 | **Quản lý Danh mục & Hãng** | CRUD 7 danh mục quần áo và 6 thương hiệu thời trang (Coolmate, Zara, Uniqlo, Routine, Elise, H&M). |
| 6 | **Hóa đơn & Khách hàng** | Tra cứu hóa đơn theo khoảng ngày/từ khóa, in lại hóa đơn, **hủy hóa đơn & tự động hoàn tồn kho bằng Transaction (Admin)**; quản lý hồ sơ khách hàng, tự động tích điểm VIP, **bảo vệ chống xóa khách đã có hóa đơn (nút xóa mờ kèm chú thích)**. |
| 7 | **Nhân sự & Báo cáo** | CRUD tài khoản nhân sự, khóa/mở khóa tài khoản; Dashboard tổng quan, biểu đồ doanh thu 12 tháng, top bán chạy, xuất báo cáo Excel (`.CSV`). |

### 1.3. Sơ đồ Use Case tổng quát

```mermaid
flowchart LR
    Admin["Chủ Shop (Admin)"]
    Staff["Thu Ngân POS (NhanVien)"]
    Kho["Quản Lý Kho (QuanLyKho)"]

    subgraph SYS["Hệ Thống Quản Lý Bán Hàng ShopViet"]
        UC1("Đăng nhập / Đăng xuất / Đổi mật khẩu")
        UC2("Xem Dashboard Tổng quan")
        UC3("Bán hàng tại quầy POS & In hóa đơn")
        UC4("Quản lý Hóa đơn bán hàng")
        UC5("Quản lý Hồ sơ Khách hàng & Tích điểm")
        UC6("Quản lý Sản phẩm & Biến thể Size/Màu")
        UC7("Quản lý Danh mục & Thương hiệu")
        UC8("Xem Cảnh báo tồn kho & Nhập kho")
        UC9("Báo cáo Doanh thu & Xuất Excel")
        UC10("Quản lý Nhân sự & Phân quyền")
    end

    Admin --> UC1
    Admin --> UC2
    Admin --> UC3
    Admin --> UC4
    Admin --> UC5
    Admin --> UC6
    Admin --> UC7
    Admin --> UC8
    Admin --> UC9
    Admin --> UC10

    Staff --> UC1
    Staff --> UC2
    Staff --> UC3
    Staff --> UC4
    Staff --> UC5

    Kho --> UC1
    Kho --> UC2
    Kho --> UC6
    Kho --> UC7
    Kho --> UC8
```

### 1.4. Ma trận Phân quyền theo Vai trò (RBAC)

| Phân hệ chức năng | Admin (Chủ shop) | NhanVien (Thu ngân) | QuanLyKho (Thủ kho) |
|:---|:---:|:---:|:---:|
| Tổng quan & Biểu đồ nhanh | Toàn quyền | Xem | Xem |
| Bán hàng tại quầy (POS) | Toàn quyền | Bán hàng & In HĐ | Không |
| Quản lý Sản phẩm & Biến thể Size/Màu | CRUD | Tra cứu | CRUD & Nhập kho |
| Danh mục, Thương hiệu & Cảnh báo kho | Toàn quyền | Không | Toàn quyền |
| Hóa đơn & Hồ sơ Khách hàng | Toàn quyền | Xem / Thêm / Sửa | Tra cứu |
| Báo cáo doanh thu, Xuất Excel & Nhân sự | Toàn quyền | Không | Không |

---

## CHƯƠNG 2 (G2): THIẾT KẾ VÀ TỔ CHỨC DỰ ÁN THEO MÔ HÌNH MVC

### 2.1. Kiến trúc 3 tầng (Clean 3-Tier MVC + DAL)

```mermaid
flowchart TD
    Browser["Trình duyệt Web (Admin / Thu ngân / Thủ kho)"]
    subgraph WEB["Tầng Presentation — QLCuaHangQuanAo.Web (ASP.NET Core 8 MVC)"]
        Views["Razor Views (.cshtml + Bootstrap 5 + Chart.js)"]
        Controllers["Controllers (Auth, Home, BanHang, SanPham, DanhMuc, HoaDon, KhachHang, NhanVien, ThongKe)"]
    end
    subgraph MODELS["Tầng Domain — QLCuaHangQuanAo.Models"]
        Entities["Entities (9 bảng CSDL) & ViewModels (POS, Dashboard, Login)"]
    end
    subgraph DAL["Tầng Data Access — QLCuaHangQuanAo.DAL"]
        EF["QLCuaHangQuanAoDbContext (EF Core 8)"]
        ADO["DatabaseHelper (ADO.NET SqlConnection)"]
        Repos["DAL Services (BanHangDAL, SanPhamDAL, DanhMucDAL, KhachHangDAL, NguoiDungDAL, ThongKeDAL)"]
    end
    DB[("Microsoft SQL Server\nDatabase: QLCuaHangQuanAo")]

    Browser <-->|HTTP / HTTPS| Controllers
    Controllers <--> Views
    Controllers --> Repos
    Repos --> EF
    Repos --> ADO
    EF <--> DB
    ADO <--> DB
    Controllers -.-> Entities
    Repos -.-> Entities
```

### 2.2. Cấu trúc thư mục Solution (`asm/src/`)
- **`QLCuaHangQuanAo.Models`**: Thực thể dữ liệu (`Entities.cs`) và các đối tượng truyền dữ liệu (`ViewModels.cs`).
- **`QLCuaHangQuanAo.DAL`**: `QLCuaHangQuanAoDbContext.cs`, `DatabaseHelper.cs` và 6 lớp nghiệp vụ truy xuất dữ liệu (`NguoiDungDAL`, `DanhMucDAL`, `SanPhamDAL`, `KhachHangDAL`, `BanHangDAL`, `ThongKeDAL`).
- **`QLCuaHangQuanAo.Web`**: 9 Controllers, hệ thống Views phong cách KiotViet (`ShopViet`), và `wwwroot/images/products/` gồm 70 hình ảnh quần áo thật.
- **`QLCuaHangQuanAo.Tests`**: Bộ kiểm thử đơn vị tự động **xUnit** (5 Test Cases).

### 2.3. Sơ đồ Lớp (Class Diagram)

```mermaid
classDiagram
    class VaiTro {
        +int MaVaiTro
        +string TenVaiTro
        +string MoTa
    }
    class NguoiDung {
        +int MaNguoiDung
        +string TenDangNhap
        +string MatKhau
        +string HoTen
        +string Email
        +string SoDienThoai
        +int MaVaiTro
        +bool TrangThai
    }
    class DanhMuc {
        +int MaDanhMuc
        +string TenDanhMuc
        +string MoTa
        +bool TrangThai
    }
    class ThuongHieu {
        +int MaThuongHieu
        +string TenThuongHieu
        +string XuatXu
    }
    class SanPham {
        +int MaSanPham
        +string MaSPCode
        +string TenSanPham
        +decimal GiaNhap
        +decimal GiaBan
        +string HinhAnh
        +bool TrangThai
    }
    class BienTheSanPham {
        +int MaBienThe
        +int MaSanPham
        +string KichThuoc
        +string MauSac
        +int SoLuongTon
        +string Barcode
    }
    class KhachHang {
        +int MaKhachHang
        +string HoTen
        +string SoDienThoai
        +string DiaChi
        +int DiemTichLuy
    }
    class HoaDon {
        +int MaHoaDon
        +string SoHoaDon
        +DateTime NgayTao
        +decimal TongTienHang
        +decimal GiamGia
        +decimal TongThanhToan
        +string PhuongThucThanhToan
        +string TrangThai
    }
    class ChiTietHoaDon {
        +int MaChiTiet
        +int MaHoaDon
        +int MaBienThe
        +int SoLuong
        +decimal DonGia
        +decimal ThanhTien
    }

    VaiTro "1" --> "0..*" NguoiDung
    DanhMuc "1" --> "0..*" SanPham
    ThuongHieu "1" --> "0..*" SanPham
    SanPham "1" --> "1..*" BienTheSanPham
    NguoiDung "1" --> "0..*" HoaDon
    KhachHang "0..1" --> "0..*" HoaDon
    HoaDon "1" --> "1..*" ChiTietHoaDon
    BienTheSanPham "1" --> "0..*" ChiTietHoaDon
```

---

## CHƯƠNG 3 (G3): THIẾT KẾ CƠ SỞ DỮ LIỆU & LỚP DAL KẾT NỐI SQL SERVER

### 3.1. Sơ đồ Thực thể Kết hợp (ERD — 9 Bảng SQL Server)

```mermaid
erDiagram
    VaiTro ||--o{ NguoiDung : "phan_quyen"
    DanhMuc ||--o{ SanPham : "chua"
    ThuongHieu ||--o{ SanPham : "san_xuat"
    SanPham ||--|{ BienTheSanPham : "co_bien_the"
    NguoiDung ||--o{ HoaDon : "lap_hoa_don"
    KhachHang ||--o{ HoaDon : "mua_hang"
    HoaDon ||--|{ ChiTietHoaDon : "gom_chi_tiet"
    BienTheSanPham ||--o{ ChiTietHoaDon : "duoc_ban"

    VaiTro {
        int MaVaiTro PK
        nvarchar TenVaiTro
        nvarchar MoTa
    }
    NguoiDung {
        int MaNguoiDung PK
        varchar TenDangNhap UK
        nvarchar MatKhau
        nvarchar HoTen
        int MaVaiTro FK
        bit TrangThai
    }
    KhachHang {
        int MaKhachHang PK
        nvarchar HoTen
        varchar SoDienThoai UK
        nvarchar DiaChi
        int DiemTichLuy
    }
    DanhMuc {
        int MaDanhMuc PK
        nvarchar TenDanhMuc
        bit TrangThai
    }
    ThuongHieu {
        int MaThuongHieu PK
        nvarchar TenThuongHieu
        nvarchar XuatXu
    }
    SanPham {
        int MaSanPham PK
        varchar MaSPCode UK
        nvarchar TenSanPham
        int MaDanhMuc FK
        int MaThuongHieu FK
        decimal GiaNhap
        decimal GiaBan
        nvarchar HinhAnh
    }
    BienTheSanPham {
        int MaBienThe PK
        int MaSanPham FK
        varchar KichThuoc
        nvarchar MauSac
        int SoLuongTon
        varchar Barcode
    }
    HoaDon {
        int MaHoaDon PK
        varchar SoHoaDon UK
        datetime NgayTao
        int MaNguoiDung FK
        int MaKhachHang FK
        decimal TongTienHang
        decimal GiamGia
        decimal TongThanhToan
        nvarchar PhuongThucThanhToan
    }
    ChiTietHoaDon {
        int MaChiTiet PK
        int MaHoaDon FK
        int MaBienThe FK
        int SoLuong
        decimal DonGia
        decimal ThanhTien
    }
```

### 3.2. Tầng kết nối dữ liệu (DAL & DatabaseHelper)
- **`DatabaseHelper.cs` (ADO.NET):** Cung cấp các phương thức thực thi truy vấn tham số hóa (`ExecuteQuery`, `ExecuteNonQuery`, `ExecuteScalar`) chống SQL Injection.
- **`QLCuaHangQuanAoDbContext.cs` (EF Core 8):** Ánh xạ ORM 9 bảng, cấu hình khóa chính/khóa ngoại, độ chính xác tiền tệ `decimal(18,2)` và chỉ mục duy nhất (`Unique Index`).
- **Script khởi tạo dữ liệu (`asm/database/QLCuaHangQuanAo.sql`):** Tạo database và nạp sẵn **3 vai trò, 4 tài khoản nhân sự, 6 khách hàng, 7 danh mục, 6 thương hiệu, 70 sản phẩm (70 ảnh thật không trùng lặp) và hơn 210 biến thể tồn kho > 10 cái**.

---

## CHƯƠNG 4 (G4): XỬ LÝ ĐĂNG NHẬP VÀ PHÂN QUYỀN HỆ THỐNG

### 4.1. Cơ chế bảo mật Cookie Authentication
- Xác thực qua `NguoiDungDAL.DangNhapAsync()`, phát hành `ClaimsPrincipal` lưu vào Cookie mã hóa `QLCuaHangQuanAo.AuthCookie` với `SlidingExpiration` 8 giờ.
- Phân quyền chặt chẽ bằng `[Authorize(Roles = "Admin,NhanVien,QuanLyKho")]` trên từng Controller/Action.

### 4.2. Danh sách tài khoản kiểm thử nội bộ

| Vai trò | Tên đăng nhập | Mật khẩu | Họ và tên | Màn hình mặc định |
|:---|:---|:---|:---|:---|
| **Chủ shop (Admin)** | `admin` | `admin123` | Trần Hoàng Nam | Tổng quan (`/Home`) |
| **Thu ngân POS** | `nhanvien` | `123456` | Lê Thu Trang | Bán hàng POS (`/BanHang`) |
| **Quản lý kho** | `kho_anh` | `123456` | Nguyễn Hoàng Anh | Quản lý Sản phẩm (`/SanPham`) |

---

## CHƯƠNG 5 (G5): NGHIỆP VỤ QUẢN LÝ BÁN HÀNG TẠI QUẦY (POS)

### 5.1. Sơ đồ Hoạt động (Activity Diagram) — Quy trình bán hàng POS

```mermaid
flowchart TD
    Start(["Bắt đầu ca bán hàng"]) --> OpenPOS["Thu ngân mở màn hình POS (/BanHang)"]
    OpenPOS --> Search["Tìm kiếm quần áo theo tên / mã SP hoặc lọc 7 danh mục"]
    Search --> PickVariant["Chọn biến thể Size & Màu sắc (+ vào đơn)"]
    PickVariant --> CheckStock{"Tồn kho đủ số lượng?"}
    CheckStock -- "Không đủ" --> AlertStock["Hiển thị cảnh báo vượt tồn kho"] --> Search
    CheckStock -- "Đủ hàng" --> AddSession["Lưu vào giỏ hàng Session & cập nhật tạm tính"]
    AddSession --> MoreItem{"Khách mua thêm món?"}
    MoreItem -- "Có" --> Search
    MoreItem -- "Không" --> SelectCust["Chọn khách hàng (hoặc tạo nhanh) & áp chiết khấu"]
    SelectCust --> PayMethod["Chọn thanh toán: Tiền mặt hoặc VietQR"]
    PayMethod --> Confirm["Xác nhận Thanh toán (Database Transaction)"]
    Confirm --> Deduct["Tạo HoaDon + ChiTietHoaDon, trừ tồn kho & cộng điểm"]
    Deduct --> Print["Mở trang chi tiết & In hóa đơn"]
    Print --> End(["Kết thúc giao dịch"])
```

### 5.2. Sơ đồ Tuần tự (Sequence Diagram) — Thanh toán & Trừ tồn kho an toàn

```mermaid
sequenceDiagram
    actor Staff as Thu ngân POS
    participant View as POS View (/BanHang)
    participant Ctrl as BanHangController
    participant DAL as BanHangDAL
    participant DB as SQL Server

    Staff->>View: Bấm chọn Size sản phẩm
    View->>Ctrl: POST /BanHang/ThemVaoGioHang(maBienThe, soLuong)
    Ctrl->>DB: Kiểm tra BienTheSanPham.SoLuongTon
    DB-->>Ctrl: Hợp lệ
    Ctrl-->>View: JSON giỏ hàng & tổng tiền

    Staff->>View: Bấm "Xác nhận thanh toán & In hóa đơn"
    View->>Ctrl: POST /BanHang/ThanhToan(GiamGia, PhuongThuc, KhachHang)
    Ctrl->>DAL: TaoHoaDonAsync(userId, maKH, giamGia, cart)
    DAL->>DB: BEGIN TRANSACTION
    DAL->>DB: INSERT HoaDon & ChiTietHoaDon
    DAL->>DB: UPDATE BienTheSanPham SET SoLuongTon = SoLuongTon - SoLuong
    DAL->>DB: UPDATE KhachHang SET DiemTichLuy += (TongThanhToan / 10000)
    alt Thành công toàn bộ
        DAL->>DB: COMMIT TRANSACTION
        DAL-->>Ctrl: Success + MaHoaDon
        Ctrl-->>View: Xóa Session Cart & trả về MaHoaDon
        View->>Staff: Hiển thị hóa đơn & In phiếu
    else Vượt tồn kho hoặc lỗi SQL
        DAL->>DB: ROLLBACK TRANSACTION
        DAL-->>Ctrl: Error message
        Ctrl-->>View: Báo lỗi an toàn, không thay đổi dữ liệu
    end
```

---

## CHƯƠNG 6 (G6): QUẢN LÝ DANH MỤC, THƯƠNG HIỆU & 70 SẢN PHẨM THỜI TRANG

| STT | Danh mục quần áo | Mã SP | Số lượng | Tồn kho / biến thể | Hình ảnh thật |
|:---:|:---|:---:|:---:|:---:|:---:|
| 1 | Áo sơ mi | `SP001` – `SP010` | 10 SP | 20 – 40 cái | 10 ảnh riêng biệt |
| 2 | Áo thun & Polo | `SP011` – `SP020` | 10 SP | 20 – 41 cái | 10 ảnh riêng biệt |
| 3 | Quần Jean / Denim | `SP021` – `SP030` | 10 SP | 20 – 41 cái | 10 ảnh riêng biệt |
| 4 | Quần Tây & Kaki | `SP031` – `SP040` | 10 SP | 20 – 41 cái | 10 ảnh riêng biệt |
| 5 | Váy & Đầm Nữ | `SP041` – `SP050` | 10 SP | 20 – 41 cái | 10 ảnh riêng biệt |
| 6 | Áo Khoác & Blazer | `SP051` – `SP060` | 10 SP | 20 – 41 cái | 10 ảnh riêng biệt |
| 7 | Áo Len & Cardigan | `SP061` – `SP070` | 10 SP | 20 – 40 cái | 10 ảnh riêng biệt |
| **Tổng** | **7 Danh mục** | **SP001 – SP070** | **70 SP** | **100% > 10 cái** | **70 ảnh không trùng** |

---

## CHƯƠNG 7 (G7): THỐNG KÊ DOANH THU, CẢNH BÁO KHO & CÁC CHỨC NĂNG MỞ RỘNG

- **Trang Tổng quan (`/Home`):** Banner chào mừng theo vai trò, lối tắt nghiệp vụ nhanh, *Kết quả bán hàng hôm nay*, biểu đồ cột *Doanh thu thuần 12 tháng* (Chart.js), *Top hàng hóa bán chạy* và *Các hoạt động gần đây*.
- **Báo cáo Doanh thu (`/ThongKe`):** Biểu đồ doanh thu (`Chart.js@4.4.4`), bảng chi tiết 12 tháng có **đánh giá tăng/giảm (%) so với tháng trước** và **Xuất Excel (`.CSV` UTF-8 BOM)**.
- **Cảnh báo tồn kho (`/ThongKe/CanhBaoTonKho`):** Lọc nhanh biến thể sắp hết theo ngưỡng tùy chỉnh.
- **Khách hàng (`/KhachHang`) & Nhân sự (`/NhanVien`):** Tích điểm thành viên VIP, lịch sử hóa đơn và Ma trận phân quyền 3 vai trò.

---

## CHƯƠNG 8 (G8): KIỂM THỬ TỰ ĐỘNG (XUNIT) & HƯỚNG DẪN TRIỂN KHAI VPS

### 8.1. Kết quả kiểm thử đơn vị tự động (xUnit — 5/5 Passed)

| STT | Tên Test Case | Kịch bản kiểm thử | Kết quả |
|:---:|:---|:---|:---:|
| 1 | `Test_DangNhap_ThanhCong_Va_ThatBai` | Xác thực đúng tài khoản trả về User; sai mật khẩu trả về `null`. | **PASS** |
| 2 | `Test_TinhToanTienGioHang_Va_GiamGia` | Kiểm tra phép tính `ThanhTien`, tổng tiền hàng và trừ chiết khấu. | **PASS** |
| 3 | `Test_BanHang_TruTonKho_ThanhCong` | Lập hóa đơn thành công và trừ chính xác `SoLuongTon` của biến thể. | **PASS** |
| 4 | `Test_BanHang_VuotQuaTonKho_BaoLoi` | Chặn bán vượt quá tồn kho và giữ nguyên số lượng kho (Rollback). | **PASS** |
| 5 | `Test_ThemDanhMuc_Va_ThuongHieu` | Kiểm tra thao tác CRUD thêm mới danh mục & thương hiệu. | **PASS** |

### 8.2. Kết quả Kiểm thử Trực tiếp trên Trình duyệt (Live E2E QA — 11/11 Passed)
- **Môi trường:** `https://localhost:7156` (**0 lỗi Console**, **0 lỗi Network**, **70/70 ảnh thật hiển thị hoàn chỉnh**).
- **Đã xác thực PASS toàn bộ:** Trang chủ 5 mục & biểu đồ Chart.js, Đăng nhập `admin`, Dashboard Tổng quan, POS Quét mã vạch Barcode (`89300101` + phím tắt `F2`/`F9`), Tính tiền khách đưa & tiền thừa (`500k` &rarr; `150.000 đ`), Hiển thị mã VietQR MB Bank trực tiếp, Thanh toán tạo đơn `HD20261127-0001` & In hóa đơn `SHOPVIET`, Kho 70 sản phẩm & Xuất Excel Kho, Chi tiết SP kèm Tem mã vạch, Cảnh báo tồn kho + Nhập nhanh `+20`, và Ma trận phân quyền 3 vai trò.

### 8.3. Hướng dẫn triển khai lên VPS (Docker / Linux + Nginx)
1. **Docker Compose:** Chạy `docker compose up -d --build` trong `asm/src` để khởi chạy SQL Server và ASP.NET Core 8 Web.
2. **Bản Publish (`publish.zip`) + Systemd + Nginx:** Giải nén vào `/var/www/vinamoda`, chạy dịch vụ Systemd, cấu hình Reverse Proxy Nginx trỏ về `http://localhost:5000` và bật HTTPS bằng Certbot.
