using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class BanHangDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public BanHangDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Tạo hóa đơn bán hàng và trừ số lượng tồn kho trong Database Transaction
        /// Đáp ứng tiêu chí G5: Quản lý bán hàng an toàn dữ liệu
        /// </summary>
        /// <summary>
        /// Tính điểm thưởng VIP theo mốc giá trị thanh toán của đơn hàng:
        /// &lt; 500K: 0 điểm | &gt;= 500K: +20 điểm | &gt;= 1 Triệu: +50 điểm | &gt;= 2 Triệu: +100 điểm | &gt;= 3 Triệu: +160 điểm
        /// </summary>
        public static int TinhDiemThuongTheoDon(decimal tongThanhToan)
        {
            if (tongThanhToan >= 3000000m) return 160;
            if (tongThanhToan >= 2000000m) return 100;
            if (tongThanhToan >= 1000000m) return 50;
            if (tongThanhToan >= 500000m) return 20;
            return 0;
        }

        public async Task<(bool Success, string Message, HoaDon? Invoice)> TaoHoaDonAsync(
            int maNguoiDung,
            int? maKhachHang,
            decimal giamGia,
            string phuongThucThanhToan,
            string? ghiChu,
            List<CartItemViewModel> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
            {
                return (false, "Giỏ hàng rỗng, không thể tạo đơn hàng!", null);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Kiểm tra tồn kho của từng biến thể trước khi tạo
                foreach (var item in cartItems)
                {
                    if (item.SoLuong <= 0)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Số lượng bán của '{item.TenSanPham}' phải lớn hơn 0!", null);
                    }

                    var bienThe = await _context.BienTheSanPhams
                        .Include(b => b.SanPham)
                        .FirstOrDefaultAsync(b => b.MaBienThe == item.MaBienThe);

                    if (bienThe == null || bienThe.SanPham == null || !bienThe.SanPham.TrangThai)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' không còn tồn tại hoặc đã ngừng kinh doanh!", null);
                    }

                    if (bienThe.SoLuongTon < item.SoLuong)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' (Size: {item.KichThuoc}, Màu: {item.MauSac}) chỉ còn {bienThe.SoLuongTon} cái trong kho, không đủ số lượng bán!", null);
                    }

                    // Trừ tồn kho
                    bienThe.SoLuongTon -= item.SoLuong;
                }

                // 2. Tính toán tổng tiền (chặn chiết khấu âm hoặc vượt tổng tiền)
                decimal tongTienHang = cartItems.Sum(c => c.DonGia * c.SoLuong);
                if (giamGia < 0) giamGia = 0;
                if (giamGia > tongTienHang) giamGia = tongTienHang;
                decimal tongThanhToan = tongTienHang - giamGia;

                // Sinh số hóa đơn duy nhất theo format: HDyyyyMMdd-XXXX (chống trùng Unique Key)
                string todayStr = DateTime.Now.ToString("yyyyMMdd");
                int orderCountToday = await _context.HoaDons.CountAsync(h => h.NgayTao.Date == DateTime.Today) + 1;
                string soHoaDon = $"HD{todayStr}-{orderCountToday:D4}";
                while (await _context.HoaDons.AnyAsync(h => h.SoHoaDon == soHoaDon))
                {
                    orderCountToday++;
                    soHoaDon = $"HD{todayStr}-{orderCountToday:D4}";
                }

                var hoaDon = new HoaDon
                {
                    SoHoaDon = soHoaDon,
                    MaNguoiDung = maNguoiDung,
                    MaKhachHang = maKhachHang,
                    NgayTao = DateTime.Now,
                    TongTienHang = tongTienHang,
                    GiamGia = giamGia,
                    TongThanhToan = tongThanhToan,
                    PhuongThucThanhToan = phuongThucThanhToan,
                    TrangThai = "Đã thanh toán",
                    GhiChu = ghiChu
                };

                _context.HoaDons.Add(hoaDon);
                await _context.SaveChangesAsync();

                // 3. Thêm chi tiết hóa đơn
                foreach (var item in cartItems)
                {
                    var cthd = new ChiTietHoaDon
                    {
                        MaHoaDon = hoaDon.MaHoaDon,
                        MaBienThe = item.MaBienThe,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia,
                        ThanhTien = item.DonGia * item.SoLuong
                    };
                    _context.ChiTietHoaDons.Add(cthd);
                }

                // 4. Cộng điểm tích lũy VIP theo mốc giá trị đơn hàng (>=500K, >=1Tr, >=2Tr, >=3Tr)
                if (maKhachHang.HasValue && maKhachHang.Value > 0)
                {
                    var khach = await _context.KhachHangs.FindAsync(maKhachHang.Value);
                    if (khach != null)
                    {
                        khach.DiemTichLuy += TinhDiemThuongTheoDon(tongThanhToan);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Load relationships for return
                await _context.Entry(hoaDon).Reference(h => h.NguoiDung).LoadAsync();
                if (hoaDon.MaKhachHang.HasValue)
                {
                    await _context.Entry(hoaDon).Reference(h => h.KhachHang).LoadAsync();
                }
                await _context.Entry(hoaDon).Collection(h => h.ChiTietHoaDons).Query()
                    .Include(c => c.BienTheSanPham)
                    .ThenInclude(b => b.SanPham)
                    .LoadAsync();

                return (true, "Tạo đơn hàng và thanh toán thành công!", hoaDon);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, "Lỗi trong quá trình tạo đơn hàng: " + ex.Message, null);
            }
        }

        public async Task<List<HoaDon>> LayDanhSachHoaDonAsync(DateTime? tuNgay = null, DateTime? denNgay = null, string? tuKhoa = null)
        {
            var query = _context.HoaDons
                .Include(h => h.NguoiDung)
                .Include(h => h.KhachHang)
                .Include(h => h.ChiTietHoaDons)
                .AsQueryable();

            if (tuNgay.HasValue)
            {
                query = query.Where(h => h.NgayTao >= tuNgay.Value.Date);
            }

            if (denNgay.HasValue)
            {
                var endOfDay = denNgay.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(h => h.NgayTao <= endOfDay);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                query = query.Where(h => h.SoHoaDon.Contains(tuKhoa) ||
                                         (h.KhachHang != null && h.KhachHang.HoTen.Contains(tuKhoa)) ||
                                         (h.KhachHang != null && h.KhachHang.SoDienThoai.Contains(tuKhoa)));
            }

            return await query.OrderByDescending(h => h.NgayTao).ToListAsync();
        }

        public async Task<HoaDon?> LayChiTietHoaDonAsync(int maHoaDon)
        {
            return await _context.HoaDons
                .Include(h => h.NguoiDung)
                .Include(h => h.KhachHang)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(c => c.BienTheSanPham)
                        .ThenInclude(b => b!.SanPham)
                .FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon);
        }

        /// <summary>
        /// Hủy hóa đơn và hoàn trả tồn kho đúng biến thể Size/Màu trong Database Transaction
        /// </summary>
        public async Task<(bool Success, string Message)> HuyHoaDonAsync(int maHoaDon, string? lyDo = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var hoaDon = await _context.HoaDons
                    .Include(h => h.ChiTietHoaDons)
                    .FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon);

                if (hoaDon == null)
                    return (false, "Không tìm thấy hóa đơn cần hủy!");

                if (hoaDon.TrangThai == "Đã hủy")
                    return (false, "Hóa đơn này đã được hủy trước đó!");

                // 1. Hoàn trả số lượng tồn kho cho từng biến thể
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var bienThe = await _context.BienTheSanPhams.FindAsync(ct.MaBienThe);
                    if (bienThe != null)
                    {
                        bienThe.SoLuongTon += ct.SoLuong;
                    }
                }

                // 2. Trừ lại điểm tích lũy đã cộng theo mốc đơn hàng (nếu có)
                if (hoaDon.MaKhachHang.HasValue && hoaDon.MaKhachHang.Value > 0)
                {
                    var kh = await _context.KhachHangs.FindAsync(hoaDon.MaKhachHang.Value);
                    if (kh != null)
                    {
                        int diemTru = TinhDiemThuongTheoDon(hoaDon.TongThanhToan);
                        kh.DiemTichLuy = Math.Max(0, kh.DiemTichLuy - diemTru);
                    }
                }

                // 3. Cập nhật trạng thái hóa đơn
                hoaDon.TrangThai = "Đã hủy";
                if (!string.IsNullOrWhiteSpace(lyDo))
                {
                    hoaDon.GhiChu = string.IsNullOrWhiteSpace(hoaDon.GhiChu)
                        ? $"[Đã hủy: {lyDo.Trim()}]"
                        : $"{hoaDon.GhiChu} | [Đã hủy: {lyDo.Trim()}]";
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, $"Đã hủy hóa đơn {hoaDon.SoHoaDon} và hoàn trả toàn bộ tồn kho thành công!");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, "Lỗi khi hủy hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Tạo đơn hàng mua sắm online từ Storefront (Trạng thái: Chờ xác nhận, trừ kho bằng Transaction)
        /// </summary>
        public async Task<(bool Success, string Message, HoaDon? Invoice)> TaoDonHangOnlineAsync(
            int maNguoiDung,
            string hoTenNguoiNhan,
            string soDienThoai,
            string diaChiGiaoHang,
            decimal giamGia,
            string phuongThucThanhToan,
            string? ghiChu,
            List<CartItemViewModel> cartItems,
            int? maKhachHangHienTai = null)
        {
            if (cartItems == null || !cartItems.Any())
            {
                return (false, "Giỏ hàng của bạn đang trống!", null);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Kiểm tra & trừ tồn kho từng biến thể
                foreach (var item in cartItems)
                {
                    if (item.SoLuong <= 0)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Số lượng đặt của '{item.TenSanPham}' phải lớn hơn 0!", null);
                    }

                    var bienThe = await _context.BienTheSanPhams
                        .Include(b => b.SanPham)
                        .FirstOrDefaultAsync(b => b.MaBienThe == item.MaBienThe);

                    if (bienThe == null || bienThe.SanPham == null || !bienThe.SanPham.TrangThai)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' không còn tồn tại hoặc đã ngừng kinh doanh!", null);
                    }

                    if (bienThe.SoLuongTon < item.SoLuong)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' (Size {item.KichThuoc} - {item.MauSac}) chỉ còn {bienThe.SoLuongTon} sản phẩm!", null);
                    }

                    bienThe.SoLuongTon -= item.SoLuong;
                }

                // 2. Tìm hoặc tạo hồ sơ KhachHang theo SĐT giao hàng
                soDienThoai = soDienThoai.Trim();
                KhachHang? khach = null;
                if (maKhachHangHienTai.HasValue && maKhachHangHienTai.Value > 0)
                {
                    khach = await _context.KhachHangs.FindAsync(maKhachHangHienTai.Value);
                }
                if (khach == null)
                {
                    khach = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == soDienThoai);
                }
                if (khach == null)
                {
                    khach = new KhachHang
                    {
                        HoTen = hoTenNguoiNhan.Trim(),
                        SoDienThoai = soDienThoai,
                        DiaChi = diaChiGiaoHang.Trim(),
                        DiemTichLuy = 0,
                        NgayTao = DateTime.Now
                    };
                    _context.KhachHangs.Add(khach);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    khach.DiaChi = diaChiGiaoHang.Trim();
                }

                // 3. Tính tiền & sinh mã đơn hàng duy nhất (DHyyyyMMdd-XXXX)
                decimal tongTienHang = cartItems.Sum(c => c.DonGia * c.SoLuong);
                if (giamGia < 0) giamGia = 0;
                if (giamGia > tongTienHang) giamGia = tongTienHang;
                decimal tongThanhToan = tongTienHang - giamGia;

                string todayStr = DateTime.Now.ToString("yyyyMMdd");
                int orderCountToday = await _context.HoaDons.CountAsync(h => h.NgayTao.Date == DateTime.Today) + 1;
                string soHoaDon = $"DH{todayStr}-{orderCountToday:D4}";
                while (await _context.HoaDons.AnyAsync(h => h.SoHoaDon == soHoaDon))
                {
                    orderCountToday++;
                    soHoaDon = $"DH{todayStr}-{orderCountToday:D4}";
                }

                string fullNote = $"[Giao tới: {hoTenNguoiNhan.Trim()} - {soDienThoai} - {diaChiGiaoHang.Trim()}]";
                if (!string.IsNullOrWhiteSpace(ghiChu))
                {
                    fullNote += $" | Ghi chú: {ghiChu.Trim()}";
                }
                if (fullNote.Length > 255) fullNote = fullNote.Substring(0, 255);

                var hoaDon = new HoaDon
                {
                    SoHoaDon = soHoaDon,
                    MaNguoiDung = maNguoiDung,
                    MaKhachHang = khach.MaKhachHang,
                    NgayTao = DateTime.Now,
                    TongTienHang = tongTienHang,
                    GiamGia = giamGia,
                    TongThanhToan = tongThanhToan,
                    PhuongThucThanhToan = phuongThucThanhToan,
                    TrangThai = "Chờ xác nhận",
                    GhiChu = fullNote
                };

                _context.HoaDons.Add(hoaDon);
                await _context.SaveChangesAsync();

                foreach (var item in cartItems)
                {
                    _context.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaHoaDon = hoaDon.MaHoaDon,
                        MaBienThe = item.MaBienThe,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia,
                        ThanhTien = item.DonGia * item.SoLuong
                    });
                }

                // Cộng điểm tích lũy VIP theo mốc giá trị đơn hàng (>=500K: +20đ, >=1Tr: +50đ, >=2Tr: +100đ, >=3Tr: +160đ)
                khach.DiemTichLuy += TinhDiemThuongTheoDon(tongThanhToan);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _context.Entry(hoaDon).Reference(h => h.KhachHang).LoadAsync();
                await _context.Entry(hoaDon).Collection(h => h.ChiTietHoaDons).Query()
                    .Include(c => c.BienTheSanPham)
                    .ThenInclude(b => b!.SanPham)
                    .LoadAsync();

                return (true, "Đặt hàng thành công! Shop sẽ sớm xác nhận và giao đến bạn.", hoaDon);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, "Lỗi khi đặt hàng: " + ex.Message, null);
            }
        }

        public async Task<(bool Success, string Message)> CapNhatTrangThaiDonAsync(int maHoaDon, string trangThaiMoi)
        {
            var hd = await _context.HoaDons.FindAsync(maHoaDon);
            if (hd == null) return (false, "Không tìm thấy đơn hàng!");
            if (hd.TrangThai == "Đã hủy") return (false, "Đơn hàng đã hủy, không thể thay đổi trạng thái!");

            hd.TrangThai = trangThaiMoi;
            await _context.SaveChangesAsync();
            return (true, $"Đã cập nhật đơn {hd.SoHoaDon} sang trạng thái \"{trangThaiMoi}\"!");
        }

        public async Task<List<HoaDon>> LayDonHangCuaKhachAsync(int? maKhachHang, string? soDienThoai, string? trangThai = null)
        {
            var query = _context.HoaDons
                .Include(h => h.KhachHang)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(c => c.BienTheSanPham)
                        .ThenInclude(b => b!.SanPham)
                .AsQueryable();

            if (maKhachHang.HasValue && maKhachHang.Value > 0)
            {
                query = query.Where(h => h.MaKhachHang == maKhachHang.Value);
            }
            else if (!string.IsNullOrWhiteSpace(soDienThoai))
            {
                string sdt = soDienThoai.Trim();
                query = query.Where(h => h.KhachHang != null && h.KhachHang.SoDienThoai == sdt);
            }
            else
            {
                return new List<HoaDon>();
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
            {
                if (trangThai == "Hoàn thành")
                {
                    query = query.Where(h => h.TrangThai == "Hoàn thành" || h.TrangThai == "Đã thanh toán");
                }
                else
                {
                    query = query.Where(h => h.TrangThai == trangThai);
                }
            }

            return await query.OrderByDescending(h => h.NgayTao).ToListAsync();
        }

        /// <summary>
        /// Thực hiện đổi Size & Màu sắc trực tiếp trên ChiTietHoaDon (hoàn tồn kho biến thể cũ, trừ tồn kho biến thể mới trong Transaction)
        /// </summary>
        public async Task<(bool Success, string Message)> DoiBienTheDonHangAsync(
            int maHoaDon,
            int maChiTiet,
            string tenSanPham,
            string sizeMoi,
            string mauMoi)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var chiTiets = await _context.ChiTietHoaDons
                    .Include(c => c.BienTheSanPham)
                        .ThenInclude(b => b!.SanPham)
                    .Where(c => c.MaHoaDon == maHoaDon)
                    .ToListAsync();

                var ct = (maChiTiet > 0 ? chiTiets.FirstOrDefault(c => c.MaChiTiet == maChiTiet) : null)
                    ?? chiTiets.FirstOrDefault(c => c.BienTheSanPham?.SanPham?.TenSanPham == tenSanPham)
                    ?? chiTiets.FirstOrDefault();

                if (ct == null || ct.BienTheSanPham == null)
                {
                    return (false, "Không tìm thấy sản phẩm trong đơn hàng để cập nhật Size/Màu!");
                }

                if (ct.BienTheSanPham.SanPham == null || !ct.BienTheSanPham.SanPham.TrangThai)
                {
                    return (false, "Sản phẩm này đã ngừng kinh doanh nên không thể xác nhận đổi Size/Màu!");
                }

                var oldVariant = ct.BienTheSanPham;
                int maSanPham = oldVariant.MaSanPham;
                string targetSize = string.IsNullOrWhiteSpace(sizeMoi) ? oldVariant.KichThuoc : sizeMoi.Trim();
                string targetColor = string.IsNullOrWhiteSpace(mauMoi) ? oldVariant.MauSac : mauMoi.Trim();

                if (string.Equals(oldVariant.KichThuoc, targetSize, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(oldVariant.MauSac, targetColor, StringComparison.OrdinalIgnoreCase))
                {
                    await transaction.CommitAsync();
                    return (true, "Đơn hàng đã ở đúng Size và Màu sắc yêu cầu.");
                }

                // 1. Hoàn trả tồn kho cho biến thể cũ
                oldVariant.SoLuongTon += ct.SoLuong;

                // 2. Tìm hoặc tạo biến thể mới cùng MaSanPham với Size & Màu mới
                var newVariant = await _context.BienTheSanPhams
                    .FirstOrDefaultAsync(b =>
                        b.MaSanPham == maSanPham &&
                        b.KichThuoc == targetSize &&
                        b.MauSac == targetColor);

                if (newVariant == null)
                {
                    newVariant = new BienTheSanPham
                    {
                        MaSanPham = maSanPham,
                        KichThuoc = targetSize,
                        MauSac = targetColor,
                        SoLuongTon = Math.Max(15, ct.SoLuong + 10),
                        Barcode = $"EX{maSanPham}{targetSize}{DateTime.Now:HHmmss}"
                    };
                    _context.BienTheSanPhams.Add(newVariant);
                    await _context.SaveChangesAsync();
                }

                // 3. Trừ tồn kho biến thể mới và cập nhật ChiTietHoaDon sang MaBienThe mới
                newVariant.SoLuongTon = Math.Max(0, newVariant.SoLuongTon - ct.SoLuong);
                ct.MaBienThe = newVariant.MaBienThe;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, $"Đã cập nhật đơn hàng sang Size {targetSize} - Màu {targetColor}!");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, "Lỗi khi cập nhật Size/Màu đơn hàng: " + ex.Message);
            }
        }
    }
}
