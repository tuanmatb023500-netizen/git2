using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class ThongKeDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public ThongKeDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsViewModel> LayThongKeTongQuanAsync()
        {
            var today = DateTime.Today;
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var stats = new DashboardStatsViewModel();

            // 1. Doanh thu hôm nay (tính cả đơn hoàn thành online & đơn tại cửa hàng)
            stats.DoanhThuHomNay = await _context.HoaDons
                .Where(h => h.NgayTao.Date == today && (h.TrangThai == "Đã thanh toán" || h.TrangThai == "Hoàn thành"))
                .SumAsync(h => h.TongThanhToan);

            // 2. Doanh thu tháng này
            stats.DoanhThuThangNay = await _context.HoaDons
                .Where(h => h.NgayTao.Month == currentMonth && h.NgayTao.Year == currentYear && (h.TrangThai == "Đã thanh toán" || h.TrangThai == "Hoàn thành"))
                .SumAsync(h => h.TongThanhToan);

            // 3. Số đơn hàng tháng này (không tính đơn đã hủy)
            stats.TongDonHangThang = await _context.HoaDons
                .CountAsync(h => h.NgayTao.Month == currentMonth && h.NgayTao.Year == currentYear && h.TrangThai != "Đã hủy");

            // 4. Tổng số loại sản phẩm đang bán & khách hàng
            stats.TongSanPham = await _context.SanPhams.CountAsync(s => s.TrangThai);
            stats.TongKhachHang = await _context.KhachHangs.CountAsync();

            // 5. Số sản phẩm biến thể sắp hết hàng (chỉ tính sản phẩm đang kinh doanh)
            stats.SanPhamSapHetHang = await _context.BienTheSanPhams
                .CountAsync(b => b.SoLuongTon <= 10 && b.SanPham != null && b.SanPham.TrangThai);

            // 6. Đơn hàng gần đây
            stats.DonHangGanDay = await _context.HoaDons
                .Include(h => h.NguoiDung)
                .Include(h => h.KhachHang)
                .OrderByDescending(h => h.NgayTao)
                .Take(6)
                .ToListAsync();

            // 7. Top 5 sản phẩm bán chạy nhất
            stats.TopSellingProducts = await _context.ChiTietHoaDons
                .Include(c => c.BienTheSanPham)
                    .ThenInclude(b => b!.SanPham)
                .Where(c => c.HoaDon != null && (c.HoaDon.TrangThai == "Đã thanh toán" || c.HoaDon.TrangThai == "Hoàn thành") && c.BienTheSanPham != null && c.BienTheSanPham.SanPham != null)
                .GroupBy(c => new { c.BienTheSanPham!.SanPham!.MaSanPham, c.BienTheSanPham.SanPham.TenSanPham, c.BienTheSanPham.SanPham.HinhAnh })
                .Select(g => new TopSellingProductDto
                {
                    TenSanPham = g.Key.TenSanPham,
                    HinhAnh = g.Key.HinhAnh ?? "/images/products/default.jpg",
                    DaBan = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.DaBan)
                .Take(5)
                .ToListAsync();

            // 8. Doanh thu 12 tháng trong năm hiện tại
            var monthlyData = await _context.HoaDons
                .Where(h => h.NgayTao.Year == currentYear && (h.TrangThai == "Đã thanh toán" || h.TrangThai == "Hoàn thành"))
                .GroupBy(h => h.NgayTao.Month)
                .Select(g => new MonthlyRevenueDto
                {
                    Thang = g.Key,
                    DoanhThu = g.Sum(x => x.TongThanhToan)
                })
                .ToListAsync();

            var fullYearList = new List<MonthlyRevenueDto>();
            for (int m = 1; m <= 12; m++)
            {
                var found = monthlyData.FirstOrDefault(x => x.Thang == m);
                fullYearList.Add(new MonthlyRevenueDto
                {
                    Thang = m,
                    DoanhThu = found?.DoanhThu ?? 0
                });
            }
            stats.DoanhThuTheoThang = fullYearList;

            return stats;
        }

        public async Task<List<BienTheSanPham>> LayDanhSachSapHetHangAsync(int nguongCanhBao = 15)
        {
            return await _context.BienTheSanPhams
                .Include(b => b.SanPham)
                .Where(b => b.SoLuongTon <= nguongCanhBao && b.SanPham != null && b.SanPham.TrangThai)
                .OrderBy(b => b.SoLuongTon)
                .ToListAsync();
        }
    }
}
