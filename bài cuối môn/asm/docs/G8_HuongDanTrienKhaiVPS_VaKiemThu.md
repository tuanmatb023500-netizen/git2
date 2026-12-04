# BÁO CÁO G8: KẾ HOẠCH KIỂM THỬ VÀ HƯỚNG DẪN TRIỂN KHAI LÊN VPS
**ĐỀ TÀI: HỆ THỐNG QUẢN LÝ BÁN HÀNG CỬA HÀNG QUẦN ÁO — SHOPVIET (PHIÊN BẢN 2026)**

---

## PHẦN 1: BÁO CÁO KIỂM THỬ HỆ THỐNG (TESTING REPORT)

### 1.1. Mục tiêu kiểm thử
Xác minh tính đúng đắn, an toàn dữ liệu và tính toàn vẹn của nghiệp vụ bán hàng, quản lý kho thời trang, phân quyền bảo mật trên mô hình MVC và Data Access Layer (DAL).

### 1.2. Môi trường kiểm thử
- **Framework kiểm thử:** xUnit (.NET 8)
- **Database kiểm thử:** In-Memory Database & Microsoft SQL Server
- **Công cụ:** Visual Studio 2022 / CLI `dotnet test`

### 1.3. Kết quả thực thi Unit Test tự động (5/5 Passed - 100%)

| STT | Tên Test Case | Mục Tiêu Kiểm Thử | Trạng Thái |
|:---:|:---|:---|:---:|
| 1 | `Test_DangNhap_ThanhCong_Va_ThatBai` | Kiểm tra xác thực tài khoản đúng mật khẩu và từ chối khi nhập sai | **PASS** |
| 2 | `Test_TinhToanTienGioHang_Va_GiamGia` | Kiểm tra độ chính xác của tổng tiền hàng và trừ chiết khấu | **PASS** |
| 3 | `Test_BanHang_TruTonKho_ThanhCong` | Kiểm tra giao dịch POS trừ chính xác số lượng tồn kho từng size/màu | **PASS** |
| 4 | `Test_BanHang_VuotQuaTonKho_BaoLoi` | Kiểm tra chặn giao dịch và rollback khi số lượng mua vượt tồn kho | **PASS** |
| 5 | `Test_ThemDanhMuc_Va_ThuongHieu` | Kiểm tra thao tác CRUD thêm mới danh mục và thương hiệu thời trang | **PASS** |

### 1.4. Kết quả Kiểm thử Trực tiếp trên Trình duyệt (Live E2E QA — 11/11 Passed)
- **Môi trường kiểm thử:** `https://localhost:7156` (0 lỗi Console, 0 lỗi Network, 140/140 ảnh thật không trùng lặp tải đầy đủ).
- **Kịch bản đạt PASS 100%:** Trang bán hàng Online `/Shop` (phong cách Elegant Minimalist Be – Nâu – Trắng, đủ 4 vai trò mẫu, 140 sản phẩm với 140 ảnh SHA256 riêng biệt, Tài khoản Người mua có Số đo & Size cá nhân, Kho Voucher, Mua lại & Đổi Size 7 ngày, Giỏ hàng tích chọn + Voucher, Thanh toán COD/VietQR), Kênh Người Bán chuẩn Shopee Seller Centre, Dashboard Tổng quan & Chart.js@4.4.4, POS Quét mã vạch Barcode (`89300101` + phím tắt `F2`/`F9`), Thanh toán trừ tồn kho & In hóa đơn `SHOPVIET`, Cảnh báo tồn kho + Nhập nhanh `+20`, và Phân quyền 4 vai trò.

---

## PHẦN 2: HƯỚNG DẪN TRIỂN KHAI LÊN VPS (VPS DEPLOYMENT GUIDE)

Hệ thống hỗ trợ 2 phương án triển khai lên máy chủ ảo VPS:

---

### PHƯƠNG ÁN A: TRIỂN KHAI BẰNG DOCKER & DOCKER-COMPOSE (KHUYÊN DÙNG - 1 LỆNH)
Áp dụng cho mọi VPS Linux (Ubuntu 22.04 / 24.04 LTS, Debian, CentOS).

#### Bước 1: Cài đặt Docker & Docker Compose trên VPS
```bash
sudo apt update && sudo apt upgrade -y
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
sudo apt install -y docker-compose-plugin
```

#### Bước 2: Tải mã nguồn lên VPS
Upload toàn bộ thư mục `asm/src` lên VPS (ví dụ thư mục `/home/ubuntu/fashion_store`):
```bash
cd /home/ubuntu/fashion_store
```

#### Bước 3: Khởi chạy hệ thống Web + SQL Server Container
```bash
docker compose up -d --build
```
Hệ thống sẽ tự động build image .NET 8 MVC và tải container Microsoft SQL Server 2022.
Trang web sẽ hoạt động trực tiếp tại: `http://<IP_VPS>:5000`

---

### PHƯƠNG ÁN B: TRIỂN KHAI TRUYỀN THỐNG VỚI NGINX VÀ SYSTEMD SERVICE (UBUNTU LINUX)

#### Bước 1: Cài đặt .NET 8 Runtime trên Ubuntu
```bash
sudo apt-get update
sudo apt-get install -y dotnet-runtime-8.0 aspnetcore-runtime-8.0
```

#### Bước 2: Xuất bản mã nguồn (Publish Release)
Tại máy local, chạy script:
```powershell
.\publish.ps1
```
Sau đó copy toàn bộ thư mục `asm/publish` lên VPS tại đường dẫn: `/var/www/cuahangquanao`.

#### Bước 3: Cấu hình Systemd Service quản lý tiến trình Kestrel
Tạo file service:
```bash
sudo nano /etc/systemd/system/cuahangquanao.service
```
Nội dung file:
```ini
[Unit]
Description=He Thong Quan Ly Cua Hang Quan Ao .NET 8 MVC
After=network.target

[Service]
WorkingDirectory=/var/www/cuahangquanao
ExecStart=/usr/bin/dotnet /var/www/cuahangquanao/QLCuaHangQuanAo.Web.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=cuahangquanao-web
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

Kích hoạt và khởi động service:
```bash
sudo systemctl daemon-reload
sudo systemctl enable cuahangquanao.service
sudo systemctl start cuahangquanao.service
sudo systemctl status cuahangquanao.service
```

#### Bước 4: Cấu hình Reverse Proxy Nginx & Tường lửa UFW
Cài đặt Nginx:
```bash
sudo apt install -y nginx
sudo nano /etc/nginx/sites-available/cuahangquanao
```
Nội dung file cấu hình Nginx:
```nginx
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com; # Hoặc IP VPS

    location / {
        proxy_pass         http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header   Upgrade $http_upgrade;
        proxy_set_header   Connection keep-alive;
        proxy_set_header   Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header   X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
    }
}
```

Bật site và kiểm tra Nginx:
```bash
sudo ln -s /etc/nginx/sites-available/cuahangquanao /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

Mở cổng tường lửa:
```bash
sudo ufw allow 'Nginx Full'
sudo ufw allow 22/tcp
sudo ufw enable
```

#### Bước 5: Cài đặt chứng chỉ SSL miễn phí (Let's Encrypt Certbot)
```bash
sudo apt install -y certbot python3-certbot-nginx
sudo certbot --nginx -d yourdomain.com -d www.yourdomain.com
```

---

## 3. TỔNG KẾT VÀ BÀN GIAO MỤC TIÊU (G1 &rarr; G8)

1. **G1:** Hoàn thiện tài liệu đặc tả yêu cầu, phân tích chức năng và thiết kế ERD.
2. **G2:** Thiết kế kiến trúc giải pháp chuẩn Clean 3-Tier MVC (.NET 8 LTS).
3. **G3:** Xây dựng đầy đủ lớp thư viện `DatabaseHelper` (ADO.NET) và phân tầng `DAL` (EF Core) kết nối SQL Server.
4. **G4:** Xác thực bằng Cookie Authentication (`SameAsRequest`), phân quyền chặt chẽ theo 4 vai trò: Chủ shop (`Admin`), Nhân viên bán hàng (`NhanVien`), Quản lý kho (`QuanLyKho`) và Khách hàng Online (`KhachHang`).
5. **G5:** Trang bán hàng Online TMĐT (`/Shop`) kết hợp Kênh Người Bán & POS, chọn kích thước, màu sắc, áp Voucher/chiết khấu, thanh toán COD / Tiền mặt / VietQR, tự động trừ tồn kho bằng Database Transaction an toàn.
6. **G6:** Quản lý 7 danh mục quần áo, 6 thương hiệu chính hãng, và bộ sưu tập **140 sản phẩm (mỗi danh mục 20 SP)** với **140 hình ảnh thật 100% không trùng lặp (SHA256)** và tồn kho > 10 cái cho mỗi biến thể.
7. **G7:** Dashboard tổng quan kinh doanh, biểu đồ Chart.js@4.4.4 doanh thu 12 tháng so sánh % tăng/giảm tháng trước, cảnh báo tồn kho, xuất báo cáo Excel (.CSV) và quản lý hồ sơ khách hàng VIP.
8. **G8:** Đầy đủ bộ Unit Test tự động (100% Pass), Dockerfile, Docker Compose và tài liệu hướng dẫn triển khai VPS chi tiết.

---

## 4. TÀI KHOẢN MẪU KIỂM THỬ (DEMO ACCOUNTS)

| Vai trò | Tên đăng nhập | Mật khẩu | Họ và tên | Chức năng chính |
|:---|:---|:---|:---|:---|
| **Chủ shop / Admin** | `admin` | `admin123` | Mai Anh Tuấn | Toàn quyền quản trị nhân sự, danh mục, 140 sản phẩm, doanh thu, đơn hàng & POS |
| **Thu ngân / Nhân viên** | `nhanvien` | `123456` | Bùi Kiến Quốc | Duyệt đơn Online, bán hàng POS, in hóa đơn, quản lý hồ sơ khách hàng |
| **Quản lý kho (Thủ kho)** | `kho_anh` | `123456` | Nguyễn Bá Hoàng Tân | Quản lý 140 sản phẩm, danh mục, nhập kho biến thể, cảnh báo tồn kho |
| **Khách hàng Online** | `khach_nam` | `123456` | Nguyễn Hữu Dương | Mua sắm quần áo tại `/Shop`, giỏ hàng Voucher, đặt đơn COD/VietQR, theo dõi đơn |
