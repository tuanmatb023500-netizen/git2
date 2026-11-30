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
- **Môi trường kiểm thử:** `https://localhost:7156` (0 lỗi Console, 0 lỗi Network, 70/70 ảnh thật tải đầy đủ).
- **Kịch bản đạt PASS 100%:** Trang chủ giới thiệu 5 mục & biểu đồ Chart.js, Đăng nhập `admin`, Dashboard Tổng quan, POS Quét mã vạch Barcode (`89300101` + phím tắt `F2`/`F9`), Tính tiền thừa (`500k` &rarr; `150.000 đ`), Hiển thị mã VietQR MB Bank, Thanh toán trừ tồn kho & In hóa đơn `HD20261127-0001` (`SHOPVIET`), Kho 70 sản phẩm & Xuất Excel Kho, Chi tiết SP kèm Tem mã vạch, Cảnh báo tồn kho + Nhập nhanh `+20`, và Ma trận phân quyền Nhân sự 3 vai trò.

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
4. **G4:** Xác thực bằng Cookie Authentication, phân quyền chặt chẽ theo 3 vai trò nội bộ chuẩn: Chủ shop (`Admin`), Thu ngân bán hàng (`NhanVien`), và Quản lý kho (`QuanLyKho`).
5. **G5:** Quản lý bán hàng tại quầy (POS) hiện đại phong cách 2026, chọn kích thước, màu sắc, chiết khấu, thanh toán tiền mặt / VietQR, tự động trừ tồn kho bằng Database Transaction an toàn.
6. **G6:** Quản lý danh mục loại quần áo, thương hiệu, và bộ sưu tập 70 sản phẩm (mỗi loại 10 sản phẩm) với 70 hình ảnh thật không trùng lặp và tồn kho > 10 cái cho mỗi biến thể.
7. **G7:** Dashboard tổng quan kinh doanh, biểu đồ Chart.js doanh thu 12 tháng, cảnh báo tồn kho, xuất báo cáo Excel (.CSV) và quản lý hồ sơ khách hàng thành viên.
8. **G8:** Đầy đủ bộ Unit Test tự động (100% Pass), Dockerfile, Docker Compose và tài liệu hướng dẫn triển khai VPS chi tiết.

---

## 4. TÀI KHOẢN MẪU KIỂM THỬ (DEMO ACCOUNTS)

| Vai trò | Tên đăng nhập | Mật khẩu | Họ và tên | Chức năng chính |
|:---|:---|:---|:---|:---|
| **Chủ shop / Admin** | `admin` | `admin123` | Trần Hoàng Nam | Toàn quyền quản trị nhân sự, danh mục, sản phẩm, doanh thu, POS |
| **Thu ngân / Bán hàng** | `nhanvien` | `123456` | Lê Thu Trang | Bán hàng tại quầy POS, in hóa đơn, quản lý hồ sơ khách hàng |
| **Quản lý kho** | `kho_anh` | `123456` | Nguyễn Hoàng Anh | Quản lý sản phẩm, danh mục, nhập kho biến thể, cảnh báo tồn kho |
