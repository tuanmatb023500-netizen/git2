# Hướng dẫn đưa ShopViet lên chạy Online miễn phí với Render (Docker) + Neon (PostgreSQL)

Nhánh **`online`** của kho mã nguồn này đã được cấu hình sẵn để chạy trên **Render.com (gói Free, Region Singapore)** kết hợp cơ sở dữ liệu **PostgreSQL Serverless trên Neon.tech (gói Free)** — **hoàn toàn miễn phí và không cần thẻ Visa**.

Khi ứng dụng khởi động lần đầu trên Neon, hệ thống tự động:
- Tạo đủ **9 bảng dữ liệu** (`VaiTro`, `NguoiDung`, `KhachHang`, `DanhMuc`, `ThuongHieu`, `SanPham`, `BienTheSanPham`, `HoaDon`, `ChiTietHoaDon`).
- Nạp sẵn **4 tài khoản demo** (có **4 nút Đăng nhập nhanh 1 chạm** ngay tại `/Auth/Login`), **8 danh mục**, **6 thương hiệu**, **160 sản phẩm × 24 biến thể (4 Size × 6 Màu)** và đơn hàng mẫu.

---

## Bước 1: Tạo cơ sở dữ liệu PostgreSQL miễn phí trên Neon.tech (1 phút)

1. Truy cập **https://neon.tech** → chọn **Sign in with GitHub** *(không cần nhập thẻ ngân hàng)*.
2. Bấm **Create Project**:
   - **Project name:** `shopviet-online`
   - **Postgres version:** `16` hoặc `17`
   - **Region:** chọn **AWS Asia Pacific (Singapore)** để truy cập từ Việt Nam nhanh nhất.
3. Sau khi tạo xong, bấm nút **Connect** → copy nguyên chuỗi **Connection string** dạng:
   ```text
   postgresql://neondb_owner:...@ep-xxxx.ap-southeast-1.aws.neon.tech/neondb?sslmode=require
   ```
   *(Ứng dụng tự động nhận diện trực tiếp định dạng `postgresql://...` của Neon, không cần chỉnh sửa lại).*

---

## Bước 2: Triển khai Web Service lên Render.com (2 phút)

1. Truy cập **https://dashboard.render.com** → chọn **Sign in with GitHub**.
2. Bấm **New +** → chọn **Blueprint** *(hoặc **Web Service**)*.
3. Chọn kho GitHub **`tuanmatb023500-netizen/git2`**:
   - Nếu chọn **Blueprint**: Render tự đọc file `render.yaml` (nhánh `online`, `Dockerfile`, region `Singapore`, plan `Free`).
   - Nếu chọn **Web Service**:
     - **Branch:** `online`
     - **Runtime:** `Docker`
     - **Region:** `Singapore (Southeast Asia)`
     - **Instance Type:** `Free`
     - **Health Check Path:** `/health`
4. Ở mục **Environment Variables**, thêm biến:
   - **Key:** `ConnectionStrings__DefaultConnection`
   - **Value:** dán nguyên chuỗi `postgresql://...` vừa copy từ Neon ở Bước 1.
5. Bấm **Deploy Web Service** (chờ khoảng 3–4 phút để Render build Docker image).

---

## Bước 3: Kiểm tra trang web Online

Khi Render báo trạng thái **Live**, truy cập:
- Trang chủ cửa hàng: **`https://shopviet-online.onrender.com`**
- Kiểm tra sức khỏe server: **`https://shopviet-online.onrender.com/health`**
- Trang đăng nhập nhanh 1 chạm 4 vai trò: **`https://shopviet-online.onrender.com/Auth/Login`**

> *Lưu ý gói Free của Render: Nếu 15 phút không có người truy cập, server sẽ tạm ngủ và mất khoảng 30–50 giây để thức dậy ở lượt mở đầu tiên. Trước giờ vào phòng bảo vệ đồ án khoảng 2 phút, bạn chỉ cần mở sẵn link 1 lần là lúc demo sẽ chạy mượt tức thì.*
