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
                    var bienThe = await _context.BienTheSanPhams
                        .Include(b => b.SanPham)
                        .FirstOrDefaultAsync(b => b.MaBienThe == item.MaBienThe);

                    if (bienThe == null)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' không còn tồn tại trong hệ thống!", null);
                    }

                    if (bienThe.SoLuongTon < item.SoLuong)
                    {
                        await transaction.RollbackAsync();
                        return (false, $"Sản phẩm '{item.TenSanPham}' (Size: {item.KichThuoc}, Màu: {item.MauSac}) chỉ còn {bienThe.SoLuongTon} cái trong kho, không đủ số lượng bán!", null);
                    }

                    // Trừ tồn kho
                    bienThe.SoLuongTon -= item.SoLuong;
                }

                // 2. Tính toán tổng tiền
                decimal tongTienHang = cartItems.Sum(c => c.DonGia * c.SoLuong);
                decimal tongThanhToan = tongTienHang - giamGia;
                if (tongThanhToan < 0) tongThanhToan = 0;

                // Sinh số hóa đơn theo format: HDyyyyMMdd-XXXX
                string todayStr = DateTime.Now.ToString("yyyyMMdd");
                int orderCountToday = await _context.HoaDons.CountAsync(h => h.NgayTao.Date == DateTime.Today) + 1;
                string soHoaDon = $"HD{todayStr}-{orderCountToday:D4}";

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

                // 4. Cộng điểm tích lũy cho khách nếu có
                if (maKhachHang.HasValue && maKhachHang.Value > 0)
                {
                    var khach = await _context.KhachHangs.FindAsync(maKhachHang.Value);
                    if (khach != null)
                    {
                        // 100.000 VNĐ = 1 điểm tích lũy
                        int diemCong = (int)(tongThanhToan / 100000);
                        khach.DiemTichLuy += diemCong;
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
                        .ThenInclude(b => b.SanPham)
                .FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon);
        }
    }
}
