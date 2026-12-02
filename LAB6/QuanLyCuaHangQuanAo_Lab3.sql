-- ========================================================
-- DỰ ÁN .NET 1 - FPT POLYTECHNIC - LAB 3
-- CHỦ ĐỀ: QUẢN LÝ CỬA HÀNG QUẦN ÁO
-- BÀI 1 (3 ĐIỂM): TẠO CSDL VÀ CÁC BẢNG DỮ LIỆU TƯƠNG ỨNG
-- ========================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyCuaHangQuanAo')
BEGIN
    ALTER DATABASE QuanLyCuaHangQuanAo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHangQuanAo;
END
GO

CREATE DATABASE QuanLyCuaHangQuanAo;
GO

USE QuanLyCuaHangQuanAo;
GO

-- 1. BẢNG CATEGORIES (Loại quần áo)
CREATE TABLE categories (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(250) NOT NULL,
    active BIT DEFAULT 1
);
GO

-- 2. BẢNG PRODUCTS (Mẫu sản phẩm thời trang)
CREATE TABLE products (
    id INT IDENTITY(1,1) PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE,
    category_id INT FOREIGN KEY REFERENCES categories(id),
    name NVARCHAR(250) NOT NULL,
    import_price DECIMAL(18,2) DEFAULT 0,
    selling_price DECIMAL(18,2) DEFAULT 0,
    image NVARCHAR(250),
    description NVARCHAR(MAX),
    active BIT DEFAULT 1
);
GO

-- 3. BẢNG PRODUCT_DETAILS (Biến thể Size & Màu sắc, Tồn kho, Barcode)
CREATE TABLE product_details (
    id INT IDENTITY(1,1) PRIMARY KEY,
    product_id INT FOREIGN KEY REFERENCES products(id),
    barcode VARCHAR(30) NOT NULL UNIQUE,
    size VARCHAR(10) NOT NULL,
    color NVARCHAR(30) NOT NULL,
    quantity_in_stock INT DEFAULT 0 CHECK (quantity_in_stock >= 0)
);
GO

-- 4. BẢNG USERS (Tài khoản nhân viên & quản lý)
CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    email VARCHAR(100) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    full_name NVARCHAR(60) NOT NULL,
    phone VARCHAR(10),
    role BIT NOT NULL, -- 0 = Nhân viên thu ngân, 1 = Quản lý
    active BIT DEFAULT 1
);
GO

-- 5. BẢNG CUSTOMERS (Khách hàng thành viên)
CREATE TABLE customers (
    id INT IDENTITY(1,1) PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE,
    name NVARCHAR(100) NOT NULL,
    phone VARCHAR(15) NOT NULL UNIQUE,
    points INT DEFAULT 0,
    active BIT DEFAULT 1
);
GO

-- 6. BẢNG BILLS (Hóa đơn bán hàng)
CREATE TABLE bills (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT FOREIGN KEY REFERENCES users(id),
    customer_id INT NULL FOREIGN KEY REFERENCES customers(id),
    code VARCHAR(10) NOT NULL UNIQUE,
    created_at DATETIME DEFAULT GETDATE(),
    total_amount DECIMAL(18,2) DEFAULT 0,
    discount_amount DECIMAL(18,2) DEFAULT 0,
    status VARCHAR(20) DEFAULT 'PAID' -- PAID / CANCELLED / RETURNED
);
GO

-- 7. BẢNG BILL_DETAILS (Chi tiết hóa đơn)
CREATE TABLE bill_details (
    id INT IDENTITY(1,1) PRIMARY KEY,
    bill_id INT FOREIGN KEY REFERENCES bills(id),
    product_detail_id INT FOREIGN KEY REFERENCES product_details(id),
    quantity INT NOT NULL CHECK (quantity > 0),
    unit_price DECIMAL(18,2) NOT NULL,
    total_price DECIMAL(18,2) NOT NULL
);
GO

-- ========================================================
-- THÊM DỮ LIỆU MẪU CHO CÁC BẢNG (SEED DATA)
-- ========================================================

-- Thêm categories
INSERT INTO categories (name, active) VALUES
(N'Áo Thun Nam Nữ', 1),
(N'Áo Sơ Mi Nam', 1),
(N'Quần Jean Slimfit', 1),
(N'Váy Đầm Thời Trang', 1);

-- Thêm products
INSERT INTO products (code, category_id, name, import_price, selling_price, image, description, active) VALUES
('SP001', 1, N'Áo Thun Cổ Tròn Cotton', 80000, 180000, 'aothun_cotton.jpg', N'Vải cotton 100% co giãn 4 chiều', 1),
('SP002', 2, N'Áo Sơ Mi Dài Tay Oxford', 150000, 320000, 'somi_oxford.jpg', N'Kiểu dáng ôm vừa vặn, chống nhăn', 1),
('SP003', 3, N'Quần Jean Nam Co Giãn', 190000, 390000, 'jean_cogian.jpg', N'Chất vải denim cao cấp, bền màu', 1);

-- Thêm product_details (Biến thể Size/Màu/Tồn kho)
INSERT INTO product_details (product_id, barcode, size, color, quantity_in_stock) VALUES
(1, '8930000101', 'M', N'Trắng', 30),
(1, '8930000102', 'L', N'Trắng', 25),
(1, '8930000103', 'M', N'Đen', 40),
(2, '8930000201', 'M', N'Xanh Dương', 15),
(2, '8930000202', 'L', N'Xanh Dương', 20),
(3, '8930000301', '30', N'Xanh Đậm', 25),
(3, '8930000302', '31', N'Xanh Đậm', 18);

-- Thêm users
INSERT INTO users (email, password, full_name, phone, role, active) VALUES
('admin@fashion.poly', '123456', N'Nguyễn Quản Lý', '0901234567', 1, 1),
('thungan@fashion.poly', '123456', N'Trần Thu Ngân', '0912345678', 0, 1);

-- Thêm customers
INSERT INTO customers (code, name, phone, points, active) VALUES
('KH001', N'Lê Minh Hoàng', '0988776655', 120, 1),
('KH002', N'Đặng Phương Mai', '0977665544', 50, 1);

-- Thêm bills
INSERT INTO bills (user_id, customer_id, code, created_at, total_amount, discount_amount, status) VALUES
(2, 1, 'HD001', GETDATE(), 360000, 0, 'PAID'),
(2, 2, 'HD002', GETDATE(), 320000, 20000, 'PAID');

-- Thêm bill_details
INSERT INTO bill_details (bill_id, product_detail_id, quantity, unit_price, total_price) VALUES
(1, 1, 2, 180000, 360000),
(2, 4, 1, 320000, 320000);

PRINT N'Khởi tạo CSDL QuanLyCuaHangQuanAo và dữ liệu mẫu thành công!';
GO
