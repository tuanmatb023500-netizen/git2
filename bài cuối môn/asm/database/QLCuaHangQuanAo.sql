-- ==========================================================
-- ĐỀ TÀI: HỆ THỐNG QUẢN LÝ CỬA HÀNG QUẦN ÁO (PHIÊN BẢN 2026)
-- CƠ SỞ DỮ LIỆU: QLCuaHangQuanAo
-- ĐẦY ĐỦ 7 DANH MỤC x 10 SẢN PHẨM = 70 SẢN PHẨM THỜI TRANG
-- MỖI BIẾN THỂ TỒN KHO > 10 CÁI (15 - 45 CÁI)
-- ==========================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QLCuaHangQuanAo')
BEGIN
    CREATE DATABASE QLCuaHangQuanAo;
END
GO

USE QLCuaHangQuanAo;
GO

-- 1. XÓA BẢNG CŨ NẾU TỒN TẠI ĐỂ TẠO MỚI
IF OBJECT_ID(N'ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE ChiTietHoaDon;
IF OBJECT_ID(N'HoaDon', N'U') IS NOT NULL DROP TABLE HoaDon;
IF OBJECT_ID(N'BienTheSanPham', N'U') IS NOT NULL DROP TABLE BienTheSanPham;
IF OBJECT_ID(N'SanPham', N'U') IS NOT NULL DROP TABLE SanPham;
IF OBJECT_ID(N'ThuongHieu', N'U') IS NOT NULL DROP TABLE ThuongHieu;
IF OBJECT_ID(N'DanhMuc', N'U') IS NOT NULL DROP TABLE DanhMuc;
IF OBJECT_ID(N'NguoiDung', N'U') IS NOT NULL DROP TABLE NguoiDung;
IF OBJECT_ID(N'KhachHang', N'U') IS NOT NULL DROP TABLE KhachHang;
IF OBJECT_ID(N'VaiTro', N'U') IS NOT NULL DROP TABLE VaiTro;
GO

-- 2. TẠO BẢNG VAI TRÒ (ROLES)
CREATE TABLE VaiTro (
    MaVaiTro INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL UNIQUE,
    MoTa NVARCHAR(255) NULL
);
GO

-- 3. TẠO BẢNG KHÁCH HÀNG (CUSTOMERS)
CREATE TABLE KhachHang (
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL UNIQUE,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(255) NULL,
    DiemTichLuy INT NOT NULL DEFAULT 0,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4. TẠO BẢNG NGƯỜI DÙNG (USERS)
CREATE TABLE NguoiDung (
    MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    SoDienThoai VARCHAR(20) NULL,
    MaVaiTro INT NOT NULL,
    MaKhachHang INT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_NguoiDung_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro),
    CONSTRAINT FK_NguoiDung_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang) ON DELETE SET NULL
);
GO

-- 5. TẠO BẢNG DANH MỤC SẢN PHẨM (CATEGORIES)
CREATE TABLE DanhMuc (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL,
    TrangThai BIT NOT NULL DEFAULT 1
);
GO

-- 6. TẠO BẢNG THƯƠNG HIỆU (BRANDS)
CREATE TABLE ThuongHieu (
    MaThuongHieu INT IDENTITY(1,1) PRIMARY KEY,
    TenThuongHieu NVARCHAR(100) NOT NULL,
    XuatXu NVARCHAR(100) NULL,
    MoTa NVARCHAR(255) NULL
);
GO

-- 7. TẠO BẢNG SẢN PHẨM QUẦN ÁO (PRODUCTS)
CREATE TABLE SanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    MaSPCode VARCHAR(30) NOT NULL UNIQUE,
    TenSanPham NVARCHAR(200) NOT NULL,
    MaDanhMuc INT NOT NULL,
    MaThuongHieu INT NOT NULL,
    GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiaBan DECIMAL(18,2) NOT NULL DEFAULT 0,
    HinhAnh NVARCHAR(500) NULL,
    MoTa NVARCHAR(MAX) NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc),
    CONSTRAINT FK_SanPham_ThuongHieu FOREIGN KEY (MaThuongHieu) REFERENCES ThuongHieu(MaThuongHieu)
);
GO

-- 8. TẠO BẢNG BIẾN THỂ SẢN PHẨM (SIZE, MÀU, TỒN KHO)
CREATE TABLE BienTheSanPham (
    MaBienThe INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    KichThuoc VARCHAR(10) NOT NULL,
    MauSac NVARCHAR(50) NOT NULL,
    SoLuongTon INT NOT NULL DEFAULT 15,
    Barcode VARCHAR(50) NULL,
    CONSTRAINT FK_BienThe_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham) ON DELETE CASCADE,
    CONSTRAINT UQ_SanPham_Size_Color UNIQUE (MaSanPham, KichThuoc, MauSac)
);
GO

-- 9. TẠO BẢNG HÓA ĐƠN BÁN HÀNG
CREATE TABLE HoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    SoHoaDon VARCHAR(30) NOT NULL UNIQUE,
    MaNguoiDung INT NOT NULL,
    MaKhachHang INT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    TongTienHang DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,2) NOT NULL DEFAULT 0,
    PhuongThucThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt',
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đã thanh toán',
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
);
GO

-- 10. TẠO BẢNG CHI TIẾT HÓA ĐƠN
CREATE TABLE ChiTietHoaDon (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    MaBienThe INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_ChiTiet_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTiet_BienThe FOREIGN KEY (MaBienThe) REFERENCES BienTheSanPham(MaBienThe)
);
GO

-- ==========================================================
-- 11. DỮ LIỆU MẪU: 3 VAI TRÒ NỘI BỘ, NHÂN SỰ & KHÁCH HÀNG
-- ==========================================================

INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES 
(N'Admin', N'Quản trị viên toàn quyền quản lý cửa hàng'),
(N'NhanVien', N'Nhân viên thu ngân và bán hàng tại quầy (POS)'),
(N'QuanLyKho', N'Nhân viên quản lý kho hàng quần áo');

INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiaChi, DiemTichLuy) VALUES
(N'Khách vãng lai', '0000000000', NULL, N'Tại quầy', 0),
(N'Nguyễn Hữu Dương', '0988776655', 'duong.nguyen@gmail.com', N'Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội', 250),
(N'Lê Thị Hương', '0977112233', 'huong.le@gmail.com', N'45 Lê Duẩn, Q. Hải Châu, Đà Nẵng', 420),
(N'Phạm Minh Tuấn', '0911223344', 'tuan.pm@gmail.com', N'120 Nguyễn Trãi, Phường Bến Thành, Quận 1, TP.HCM', 180),
(N'Vũ Thị Mai Anh', '0934567890', 'maianh.vu@gmail.com', N'72 Thái Hà, Đống Đa, Hà Nội', 310),
(N'Đặng Quốc Huy', '0966554433', 'huy.dang@gmail.com', N'254 Phan Xích Long, Phú Nhuận, TP.HCM', 95);

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, Email, SoDienThoai, MaVaiTro, MaKhachHang, TrangThai) VALUES
('admin', 'admin123', N'Mai Anh Tuấn', 'tuan.mai@fashionstore2026.vn', '0908889999', 1, NULL, 1),
('nhanvien', '123456', N'Bùi Kiến Quốc', 'quoc.bui@fashionstore2026.vn', '0912345678', 2, NULL, 1),
('thungan_thu', '123456', N'Phạm Minh Thư', 'minhthu.pos@fashionstore2026.vn', '0912345679', 2, NULL, 1),
('kho_anh', '123456', N'Nguyễn Bá Hoàng Tân', 'tan.nguyen@fashionstore2026.vn', '0933445566', 3, NULL, 1);

-- 7 DANH MỤC SẢN PHẨM THỜI TRANG
INSERT INTO DanhMuc (TenDanhMuc, MoTa) VALUES
(N'Áo sơ mi', N'Sơ mi nam nữ công sở, dạo phố thanh lịch cao cấp'),
(N'Áo thun & Polo', N'Áo thun basic, form rộng, áo polo cotton thoáng mát'),
(N'Quần Jean / Denim', N'Quần jean slim-fit, ống suông, ống rộng thời thượng'),
(N'Quần Tây & Kaki', N'Quần âu may đo, quần short kaki năng động'),
(N'Váy & Đầm Nữ', N'Đầm xòe hoa nhí, đầm dạ tiệc ôm body quyến rũ'),
(N'Áo Khoác & Blazer', N'Áo khoác gió 2 lớp, bomber, blazer phong cách Hàn Quốc'),
(N'Áo Len & Cardigan', N'Áo len dệt kim, cardigan mùa thu đông mềm mịn');

-- THƯƠNG HIỆU THỜI TRANG
INSERT INTO ThuongHieu (TenThuongHieu, XuatXu, MoTa) VALUES
(N'Coolmate', N'Việt Nam', N'Thời trang ứng dụng chất lượng cao cho người Việt'),
(N'Zara', N'Tây Ban Nha', N'Thời trang nhanh dẫn đầu xu hướng quốc tế'),
(N'Uniqlo', N'Nhật Bản', N'Phong cách LifeWear tối giản và bền bỉ'),
(N'Routine', N'Việt Nam', N'Thương hiệu thời trang nam nữ hiện đại, tối giản'),
(N'Elise', N'Việt Nam', N'Thời trang cao cấp nữ phái đẹp'),
(N'H&M', N'Thụy Điển', N'Thời trang đa dạng, phong cách tươi trẻ');

-- ==========================================================
-- 12. DỮ LIỆU 70 SẢN PHẨM THỜI TRANG (MỖI LOẠI 10 SẢN PHẨM)
-- ==========================================================

-- LOẠI 1: ÁO SƠ MI (10 SP: SP001 -> SP010)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP001', N'Áo Sơ Mi Nam Trắng Oxford Cổ Bẻ Cao Cấp', 1, 1, 190000, 350000, '/images/products/somi_trang.jpg', N'Áo sơ mi trắng Oxford 100% cotton chống nhăn, form Regular-fit lịch lãm.'),
('SP002', N'Áo Sơ Mi Nam Kẻ Caro Dài Tay Trẻ Trung', 1, 4, 180000, 340000, '/images/products/somi_ke.jpg', N'Họa tiết caro trẻ trung, chất vải cotton pha sợi chống nhăn nhẹ mát.'),
('SP003', N'Áo Sơ Mi Nam Đen Dài Tay Slim-fit Kháng Khuẩn', 1, 1, 195000, 360000, '/images/products/somi_den.jpg', N'Chất vải bamboo kháng khuẩn, khử mùi tối đa, màu đen quyền lực sang trọng.'),
('SP004', N'Áo Sơ Mi Lụa Cổ V Nữ Thanh Lịch Công Sở', 1, 5, 220000, 420000, '/images/products/somi_lua.jpg', N'Lụa satin óng ả mềm mịn, dáng suông tôn dáng cho phái nữ công sở.'),
('SP005', N'Áo Sơ Mi Denim Nam Rửa Màu Vintage Bền Đẹp', 1, 2, 250000, 480000, '/images/products/somi_denim.jpg', N'Chất denim wash phong trần, nút cài kim loại đồng chắc chắn đậm chất nam tính.'),
('SP006', N'Áo Sơ Mi Cổ Tàu Nam Dáng Rộng Phong Cách Hàn Quốc', 1, 4, 185000, 350000, '/images/products/somi_hanquoc.jpg', N'Cổ tàu hiện đại, chất đũi tự nhiên mát lạnh, form suông thoáng mát.'),
('SP007', N'Áo Sơ Mi Ngắn Tay Họa Tiết Tropical Dạo Phố', 1, 6, 160000, 290000, '/images/products/somi_7.jpg', N'Họa tiết mùa hè nhiệt đới rực rỡ, vải rayon mềm nhẹ mát mẻ.'),
('SP008', N'Áo Sơ Mi Nữ Trắng Dáng Croptop Năng Động', 1, 5, 175000, 320000, '/images/products/somi_8.jpg', N'Thiết kế croptop thời thượng, dễ phối cùng chân váy cạp cao hoặc quần jean.'),
('SP009', N'Áo Sơ Mi Dạ Flannel Kẻ Caro Khoác Ngoài', 1, 3, 230000, 450000, '/images/products/somi_9.jpg', N'Vải dạ flannel dày dặn giữ ấm, phối 2 túi ngực tiện lợi mùa thu đông.'),
('SP010', N'Áo Sơ Mi Nam Vải Linen Đũi Thoáng Khí Mùa Hè', 1, 1, 210000, 390000, '/images/products/somi_10.jpg', N'100% sợi lanh tự nhiên cao cấp, bề mặt vải mộc mạc tinh tế.');

-- LOẠI 2: ÁO THUN & POLO (10 SP: SP011 -> SP020)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP011', N'Áo Polo Nam Cotton Pima Phối Bo Dệt', 2, 1, 160000, 299000, '/images/products/polo_navy.jpg', N'Sợi bông Pima cao cấp mềm mại gấp đôi cotton thường, co giãn 4 chiều.'),
('SP012', N'Áo Thun Unisex Heavyweight Cotton 250gsm', 2, 1, 120000, 220000, '/images/products/aothun_oversize.jpg', N'Định lượng 250gsm dày dặn, bo cổ dệt bền bỉ không bai dão.'),
('SP013', N'Áo Thun Nam Đen Trơn Cổ Tròn Cotton 100%', 2, 4, 110000, 199000, '/images/products/aothun_den.jpg', N'Màu đen basic không phai màu, thấm hút mồ hôi cực tốt.'),
('SP014', N'Áo Thun Graphic Streetwear In Nổi Cao Cấp', 2, 6, 135000, 260000, '/images/products/aothun_graphic.jpg', N'Họa tiết in nổi 3D phong cách đường phố năng động năm 2026.'),
('SP015', N'Áo Polo Dệt Kim Kẻ Sọc Retro Cổ Cổ Điển', 2, 4, 190000, 360000, '/images/products/polo_soc.jpg', N'Len dệt kim mỏng nhẹ phối sọc tinh tế phong cách quý ông cổ điển.'),
('SP016', N'Áo Polo Thể Thao Nam Thoáng Khí Quick-Dry', 2, 1, 145000, 280000, '/images/products/aothun_6.jpg', N'Vải poly mè thể thao khô nhanh, chống tia UV khi vận động ngoài trời.'),
('SP017', N'Áo Thun Nữ Cổ Vuông Dệt Gân Tôn Dáng', 2, 5, 115000, 210000, '/images/products/aothun_7.jpg', N'Chất thun tăm co giãn ôm nhẹ, khoe xương quai xanh thanh mảnh.'),
('SP018', N'Áo Thun Dài Tay Unisex Thu Đông Dáng Rộng', 2, 3, 140000, 270000, '/images/products/aothun_8.jpg', N'Áo thun tay dài bo gấu cổ tay, vải cotton mềm mại thời tiết se lạnh.'),
('SP019', N'Áo Polo Nữ Form Croptop Thêu Chữ Trẻ Trung', 2, 6, 130000, 250000, '/images/products/aothun_9.jpg', N'Thiết kế năng động dành cho các bạn nữ dạo phố, thể thao tennis.'),
('SP020', N'Áo Thun Nam Cổ Tim V-Neck Mềm Mịn Co Giãn', 2, 1, 110000, 195000, '/images/products/aothun_10.jpg', N'Cổ tim nam tính, chất modal kết hợp cotton cho cảm giác mát lạnh.');

-- LOẠI 3: QUẦN JEAN / DENIM (10 SP: SP021 -> SP030)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP021', N'Quần Jean Nam Slim-fit Co Giãn 2 Chiều', 3, 2, 280000, 520000, '/images/products/jean_slim.jpg', N'Vải denim wash mềm nhẹ, giữ form chuẩn, đường chỉ đôi bền bỉ.'),
('SP022', N'Quần Jean Nữ Ống Rộng Cạp Cao Hack Dáng', 3, 2, 270000, 490000, '/images/products/jean_ongrong.jpg', N'Dáng Wide-leg che khuyết điểm chân, cạp cao tôn eo thon gọn.'),
('SP023', N'Quần Jean Nam Rách Gối Cá Tính Streetwear', 3, 6, 290000, 550000, '/images/products/jean_rach.jpg', N'Vết cào rách laser sắc sảo, chất jean dày dặn co giãn nhẹ.'),
('SP024', N'Quần Jean Trắng Kem Ống Suông Unisex', 3, 4, 275000, 510000, '/images/products/jean_trang.jpg', N'Tông màu trắng ngà dễ phối đồ, chất vải không lộ không bai.'),
('SP025', N'Quần Jean Baggy Nam Rộng Rãi Thoải Mái', 3, 4, 285000, 530000, '/images/products/jean_baggy.jpg', N'Form baggy rộng ở đùi thon dần về gấu, mặc cả ngày không gò bó.'),
('SP026', N'Quần Jean Nữ Ống Loe Bootcut Phong Cách Retro', 3, 5, 295000, 560000, '/images/products/jean_7.jpg', N'Ống loe nhẹ tôn đôi chân dài miên man, màu xanh đậm thời thượng.'),
('SP027', N'Quần Short Jean Nam Rách Lai Năng Động', 3, 1, 180000, 320000, '/images/products/short_jeans.jpg', N'Độ dài ngang đùi vừa vặn, lai quần sờn nhẹ cá tính mùa hè.'),
('SP028', N'Quần Jean Nam Ống Đứng Regular Fit Tối Màu', 3, 3, 270000, 499000, '/images/products/jean_8.jpg', N'Dáng quần suông thẳng đứng chuẩn công sở, màu chàm đậm lịch thiệp.'),
('SP029', N'Quần Jean Nữ Skinny Ôm Dáng Co Giãn Tối Đa', 3, 5, 260000, 480000, '/images/products/jean_9.jpg', N'Độ co giãn 4 chiều ôm trọn đôi chân, khóa kéo đồng trơn tru.'),
('SP030', N'Quần Jean Unisex Wash Xám Khói Thời Thượng', 3, 2, 300000, 580000, '/images/products/jean_10.jpg', N'Công nghệ wash màu xám khói độc đáo dẫn đầu xu hướng 2026.');

-- LOẠI 4: QUẦN TÂY & KAKI (10 SP: SP031 -> SP040)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP031', N'Quần Tây Nam Hàn Quốc Xếp Ly Sang Trọng', 4, 4, 260000, 480000, '/images/products/quantay_den.jpg', N'Vải tuyết mưa cao cấp, đứng dáng, chống nhăn tuyệt đối công sở.'),
('SP032', N'Quần Short Kaki Nam Co Giãn Trẻ Trung', 4, 1, 140000, 260000, '/images/products/short_kaki.jpg', N'Chất kaki cotton co giãn, dài trên gối vừa vặn năng động.'),
('SP033', N'Quần Tây Nam Xám Ghi Dáng Slimfit Công Sở', 4, 4, 265000, 490000, '/images/products/quantay_xam.jpg', N'Tông màu xám ghi thanh lịch, cạp có tăng đơ co giãn tiện lợi.'),
('SP034', N'Quần Dài Kaki Nam Ống Suông Màu Be Vintage', 4, 1, 230000, 420000, '/images/products/quankaki_be.jpg', N'Chất kaki chéo dệt dày dặn, màu be kem phong cách Hàn Quốc.'),
('SP035', N'Quần Tây Nữ Cạp Cao Xếp Ly Ống Rộng Thanh Lịch', 4, 5, 250000, 470000, '/images/products/quantay_5.jpg', N'Quần tây nữ ống suông dài che khuyết điểm, cạp cao tôn dáng.'),
('SP036', N'Quần Kaki Túi Hộp Cargo Nam Nữ Năng Động', 4, 6, 270000, 510000, '/images/products/quantay_6.jpg', N'Thiết kế 6 túi hộp tiện lợi phong cách dã ngoại, streetwear.'),
('SP037', N'Quần Tây Nam Co Giãn Lưng Thun Tiện Lợi', 4, 3, 240000, 450000, '/images/products/quantay_7.jpg', N'Lưng thun ẩn thông minh, vừa vặn bụng bia hay vận động cả ngày.'),
('SP038', N'Quần Short Nữ Kaki Cạp Cao Kèm Thắt Lưng', 4, 5, 150000, 280000, '/images/products/quantay_8.jpg', N'Thiết kế xếp ly xòe nhẹ kèm đai lưng thanh lịch cho nữ.'),
('SP039', N'Quần Jogger Kaki Bo Gấu Năng Động', 4, 4, 220000, 390000, '/images/products/quantay_9.jpg', N'Bo thun cổ chân gọn gàng, phối túi khóa kéo phong cách thể thao.'),
('SP040', N'Quần Tây Nam Kẻ Caro Chìm Lịch Lãm', 4, 3, 280000, 520000, '/images/products/quantay_10.jpg', N'Họa tiết caro chìm tinh tế, chất len pha cao cấp mùa thu đông.');

-- LOẠI 5: VÁY & ĐẦM NỮ (10 SP: SP041 -> SP050)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP041', N'Đầm Xòe Nữ Voan Tơ Hoa Nhí Vintage', 5, 5, 320000, 650000, '/images/products/dam_hoa.jpg', N'Voan tơ mềm nhẹ bay bổng, có lót trong tinh tế, họa tiết hoa nhí.'),
('SP042', N'Đầm Body Nữ Dạ Tiệc Cổ Vuông Quyến Rũ', 5, 5, 290000, 580000, '/images/products/dam_body_den.jpg', N'Chất vải umi dệt kim co giãn ôm đường cong cơ thể, màu đen sang trọng.'),
('SP043', N'Đầm Trắng Dự Tiệc Dáng Dài Trễ Vai Tinh Khôi', 5, 5, 350000, 720000, '/images/products/dam_trang.jpg', N'Màu trắng tinh khôi thiết kế trễ vai quyến rũ, tùng váy xòe bồng bềnh.'),
('SP044', N'Đầm Suông Nữ Vải Đũi Dạo Phố Thoải Mái', 5, 5, 220000, 420000, '/images/products/dam_suong.jpg', N'Vải đũi xước tự nhiên thoáng mát, form suông giấu bụng hiệu quả.'),
('SP045', N'Chân Váy Chữ A Công Sở Dáng Ngắn Tôn Chân', 5, 4, 160000, 299000, '/images/products/chanvay_chua.jpg', N'Chân váy chữ A tôn dáng, có quần bảo hộ bên trong an toàn.'),
('SP046', N'Chân Váy Xếp Ly Tennis Nữ Trẻ Trung', 5, 6, 150000, 280000, '/images/products/chanvay_xeply.jpg', N'Xếp ly sắc sảo không mất nếp sau giặt, phong cách nữ sinh Hàn Quốc.'),
('SP047', N'Đầm Yếm Jean Nữ Phong Cách Năng Động', 5, 2, 260000, 490000, '/images/products/dam_7.jpg', N'Chất jean mềm wash nhẹ, có thể phối cùng áo thun hoặc sơ mi.'),
('SP048', N'Đầm Sơ Mi Nữ Kèm Đai Thắt Eo Lịch Sự', 5, 4, 280000, 540000, '/images/products/dam_8.jpg', N'Cổ sơ mi thanh lịch có kèm đai lưng tạo eo thon gọn công sở.'),
('SP049', N'Chân Váy Jean Midi Xẻ Tà Trước Thời Trang', 5, 2, 230000, 440000, '/images/products/dam_9.jpg', N'Dáng dài qua gối xẻ tà trước bước đi thoải mái, cá tính quyến rũ.'),
('SP050', N'Đầm Babydoll Nữ Cổ Sen Dễ Thương Đi Chơi', 5, 6, 210000, 399000, '/images/products/dam_10.jpg', N'Form babydoll bồng bềnh đáng yêu, chất liệu cotton thô giữ form.');

-- LOẠI 6: ÁO KHOÁC & BLAZER (10 SP: SP051 -> SP060)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP051', N'Áo Khoác Gió Unisex 2 Lớp Chống Nước', 6, 3, 220000, 399000, '/images/products/khoac_gio.jpg', N'Công nghệ tráng PU cản gió và chống nước đi mưa nhẹ, khóa YKK bền bỉ.'),
('SP052', N'Áo Hoodie Nỉ Bông Unisex Form Rộng Oversize', 6, 6, 210000, 390000, '/images/products/hoodie_oversize.jpg', N'Chất nỉ bông ấm áp, mũ 2 lớp đứng form, phong cách Streetwear 2026.'),
('SP053', N'Áo Blazer Nam Nữ Dáng Suông Chuẩn Hàn Quốc', 6, 4, 380000, 750000, '/images/products/blazer_hanquoc.jpg', N'May 2 lớp tỉ mỉ, đệm vai tinh tế, tông màu nâu tây thời thượng.'),
('SP054', N'Áo Khoác Da Biker Nam Nữ Khóa Chéo Cá Tính', 6, 2, 450000, 890000, '/images/products/khoac_da.jpg', N'Chất da PU cao cấp không bong tróc, phụ kiện khóa kim loại sáng bóng.'),
('SP055', N'Áo Khoác Denim Bò Nam Form Rộng Bụi Bặm', 6, 2, 340000, 650000, '/images/products/khoac_denim.jpg', N'Vải bò denim 14oz dày dặn, màu wash cổ điển bền bỉ cùng năm tháng.'),
('SP056', N'Áo Khoác Bomber Kaki Nam 2 Lớp Dày Dặn', 6, 1, 290000, 560000, '/images/products/bomber_nam.jpg', N'Bo thun dệt kim cổ tay và gấu áo, túi cài tay áo tiện lợi.'),
('SP057', N'Áo Khoác Phao Lông Vũ Siêu Nhẹ Giữ Ấm', 6, 3, 420000, 820000, '/images/products/khoac_7.jpg', N'Trọng lượng siêu nhẹ chỉ 300g, cách nhiệt lông vũ giữ ấm mùa đông.'),
('SP058', N'Áo Măng Tô Dạ Nữ Dáng Dài Sang Trọng', 6, 5, 480000, 950000, '/images/products/khoac_8.jpg', N'Dạ ép lông cừu mềm mượt, dáng dài phong cách quý cô châu Âu.'),
('SP059', N'Áo Khoác Dù Thể Thao Nam Cản Gió Phối Màu', 6, 1, 230000, 430000, '/images/products/khoac_9.jpg', N'Chất dù 2 lớp phối màu trẻ trung, có túi khóa an toàn khi chạy bộ.'),
('SP060', N'Áo Hoodie Nỉ Khóa Kéo Zip Có Mũ Dáng Rộng', 6, 6, 225000, 420000, '/images/products/khoac_10.jpg', N'Khóa kéo 2 chiều mượt mà, tiện lợi mặc khoác ngoài hàng ngày.');

-- LOẠI 7: ÁO LEN & CARDIGAN (10 SP: SP061 -> SP070)
INSERT INTO SanPham (MaSPCode, TenSanPham, MaDanhMuc, MaThuongHieu, GiaNhap, GiaBan, HinhAnh, MoTa) VALUES
('SP061', N'Áo Cardigan Len Dệt Kim Phong Cách Thu Đông', 7, 3, 230000, 420000, '/images/products/cardigan_len.jpg', N'Len dệt kim cao cấp mềm mại không ngứa ráp, khuy đồi mồi vintage.'),
('SP062', N'Áo Len Cổ Tròn Dệt Sợi Cotton Dày Dặn', 7, 3, 240000, 450000, '/images/products/aolen_cotron.jpg', N'Chất sợi cotton tự nhiên ấm áp, dễ phối cùng sơ mi bên trong.'),
('SP063', N'Áo Len Cổ Lọ Nam Nữ Giữ Ấm Cực Tốt', 7, 3, 250000, 480000, '/images/products/aolen_colo.jpg', N'Cổ lọ ôm gọn chống gió lùa, chất len co giãn thoải mái không bí.'),
('SP064', N'Áo Gile Len Họa Tiết Quả Trám Vintage', 7, 4, 180000, 350000, '/images/products/aolen_gile.jpg', N'Họa tiết quả trám cổ điển, mặc ngoài sơ mi trắng chuẩn học đường.'),
('SP065', N'Áo Cardigan Croptop Nữ Len Tăm Mềm Mịn', 7, 5, 170000, 320000, '/images/products/aolen_5.jpg', N'Dáng croptop trẻ trung, len tăm mềm co giãn ôm nhẹ đường cong.'),
('SP066', N'Áo Len Vặn Thừng Nam Cổ Tròn Dày Dặn', 7, 4, 270000, 520000, '/images/products/aolen_6.jpg', N'Đường vặn thừng dày bản nam tính, sợi len cao cấp không xù lông.'),
('SP067', N'Áo Len Dáng Rộng Oversize Phong Cách Ulzzang', 7, 6, 240000, 460000, '/images/products/aolen_7.jpg', N'Form rộng cá tính thời thượng, bảng màu pastel trẻ trung.'),
('SP068', N'Áo Gile Len Cổ Chữ V Dáng Suông Nam Nữ', 7, 1, 175000, 340000, '/images/products/aolen_8.jpg', N'Cổ V viền kẻ sọc năng động, phối đồ đa dạng cả 4 mùa.'),
('SP069', N'Áo Cardigan Dài Tay Kèm Khuy Kim Loại Sang Trọng', 7, 5, 260000, 490000, '/images/products/aolen_9.jpg', N'Khuy kim loại mạ vàng cao cấp, chất dệt kim dày dặn chuẩn form.'),
('SP070', N'Áo Len Mỏng Dệt Kim Cổ Tim Phối Sơ Mi', 7, 3, 210000, 399000, '/images/products/aolen_10.jpg', N'Chất len mỏng nhẹ thoáng mát, phù hợp mặc trong vest hoặc sơ mi.');

-- ==========================================================
-- 13. TẠO BIẾN THỂ SIZE/MÀU CHO 70 SẢN PHẨM (TỒN KHO > 10 CÁI)
-- ==========================================================

-- Áp dụng vòng lặp sinh biến thể chuẩn cho cả 70 sản phẩm
DECLARE @i INT = 1;
WHILE @i <= 70
BEGIN
    -- Size M / Size 29
    INSERT INTO BienTheSanPham (MaSanPham, KichThuoc, MauSac, SoLuongTon, Barcode)
    VALUES (@i, 
            CASE WHEN @i BETWEEN 21 AND 40 THEN '29' ELSE 'M' END, 
            N'Tiêu chuẩn', 
            25 + (@i % 15), 
            '893' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3) + '01');

    -- Size L / Size 30
    INSERT INTO BienTheSanPham (MaSanPham, KichThuoc, MauSac, SoLuongTon, Barcode)
    VALUES (@i, 
            CASE WHEN @i BETWEEN 21 AND 40 THEN '30' ELSE 'L' END, 
            N'Tiêu chuẩn', 
            30 + (@i % 12), 
            '893' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3) + '02');

    -- Size XL / Size 31
    INSERT INTO BienTheSanPham (MaSanPham, KichThuoc, MauSac, SoLuongTon, Barcode)
    VALUES (@i, 
            CASE WHEN @i BETWEEN 21 AND 40 THEN '31' ELSE 'XL' END, 
            N'Tiêu chuẩn', 
            20 + (@i % 10), 
            '893' + RIGHT('000' + CAST(@i AS VARCHAR(3)), 3) + '03');

    SET @i = @i + 1;
END;

-- Thêm một số biến thể màu sắc phong phú cho các sản phẩm tiêu biểu
INSERT INTO BienTheSanPham (MaSanPham, KichThuoc, MauSac, SoLuongTon, Barcode) VALUES
(1, 'M', N'Xanh Nhạt', 30, '89300104'),
(1, 'L', N'Xanh Nhạt', 35, '89300105'),
(11, 'M', N'Đen', 40, '89301104'),
(11, 'L', N'Đen', 35, '89301105'),
(21, '32', N'Xanh Đậm', 28, '89302104'),
(31, '32', N'Đen Than', 32, '89303104'),
(41, 'S', N'Hoa Đỏ', 22, '89304104'),
(51, 'XL', N'Xanh Rêu', 30, '89305104'),
(61, 'L', N'Nâu Ấm', 26, '89306104');

-- ==========================================================
-- 14. HÓA ĐƠN MẪU & CHI TIẾT
-- ==========================================================
INSERT INTO HoaDon (SoHoaDon, MaNguoiDung, MaKhachHang, NgayTao, TongTienHang, GiamGia, TongThanhToan, PhuongThucThanhToan, TrangThai, GhiChu) VALUES
('HD20261101-0001', 2, 2, '2026-11-01 10:30:00', 870000, 50000, 820000, N'Tiền mặt', N'Đã thanh toán', N'Khách VIP Cầu Giấy'),
('HD20261103-0002', 2, 3, '2026-11-03 14:15:00', 1170000, 70000, 1100000, N'Chuyển khoản QR', N'Đã thanh toán', N'Thanh toán quét mã VietQR'),
('HD20261106-0003', 3, 4, '2026-11-06 17:45:00', 740000, 0, 740000, N'Tiền mặt', N'Đã thanh toán', N'Khách mua trực tiếp tại quầy'),
('HD20261110-0004', 2, 5, '2026-11-10 19:20:00', 1400000, 100000, 1300000, N'Chuyển khoản QR', N'Đã thanh toán', N'Đơn hàng bộ sưu tập thu đông');

INSERT INTO ChiTietHoaDon (MaHoaDon, MaBienThe, SoLuong, DonGia, ThanhTien) VALUES
(1, 1, 1, 350000, 350000),
(1, 4, 1, 520000, 520000),
(2, 2, 1, 340000, 340000),
(2, 5, 1, 490000, 490000),
(3, 3, 1, 360000, 360000),
(3, 6, 1, 380000, 380000),
(4, 7, 1, 750000, 750000),
(4, 8, 1, 650000, 650000);
GO

PRINT N'Cập nhật thành công 70 SẢN PHẨM THỜI TRANG (MỖI LOẠI 10 SP) ĐẦY ĐỦ HÌNH ẢNH VÀ BIẾN THỂ TỒN KHO > 10 CÁI!';
GO
