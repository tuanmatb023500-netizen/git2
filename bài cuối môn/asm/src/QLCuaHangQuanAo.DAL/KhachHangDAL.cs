using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class KhachHangDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public KhachHangDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        public async Task<List<KhachHang>> LayTatCaAsync(string? tuKhoa = null)
        {
            var query = _context.KhachHangs
                .Include(k => k.HoaDons)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                query = query.Where(k => k.HoTen.Contains(tuKhoa) || k.SoDienThoai.Contains(tuKhoa) || (k.Email != null && k.Email.Contains(tuKhoa)));
            }
            return await query.OrderByDescending(k => k.MaKhachHang).ToListAsync();
        }

        public async Task<KhachHang?> LayTheoIdAsync(int id)
        {
            return await _context.KhachHangs
                .Include(k => k.HoaDons)
                    .ThenInclude(h => h.ChiTietHoaDons)
                        .ThenInclude(c => c.BienTheSanPham)
                            .ThenInclude(b => b!.SanPham)
                .FirstOrDefaultAsync(k => k.MaKhachHang == id);
        }

        public async Task<KhachHang?> LayTheoSoDienThoaiAsync(string sdt)
        {
            return await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == sdt);
        }

        public async Task<KhachHang?> LayTheoEmailAsync(string email)
        {
            string normalized = email.Trim().ToLower();
            return await _context.KhachHangs.FirstOrDefaultAsync(k => k.Email != null && k.Email.ToLower() == normalized);
        }

        public async Task<KhachHang> ThemHoacLayKhachHangAsync(string hoTen, string soDienThoai)
        {
            var kh = await LayTheoSoDienThoaiAsync(soDienThoai);
            if (kh != null) return kh;

            kh = new KhachHang
            {
                HoTen = hoTen,
                SoDienThoai = soDienThoai,
                DiaChi = "Tại quầy",
                DiemTichLuy = 0,
                NgayTao = System.DateTime.Now
            };
            _context.KhachHangs.Add(kh);
            await _context.SaveChangesAsync();
            return kh;
        }

        public async Task<bool> ThemAsync(KhachHang kh)
        {
            _context.KhachHangs.Add(kh);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CapNhatAsync(KhachHang kh)
        {
            var existing = await _context.KhachHangs.FindAsync(kh.MaKhachHang);
            if (existing == null) return false;

            if (!string.IsNullOrWhiteSpace(kh.SoDienThoai) &&
                await _context.KhachHangs.AnyAsync(k => k.SoDienThoai == kh.SoDienThoai && k.MaKhachHang != kh.MaKhachHang))
            {
                return false;
            }

            existing.HoTen = kh.HoTen;
            existing.SoDienThoai = kh.SoDienThoai;
            existing.Email = kh.Email;
            existing.DiaChi = kh.DiaChi;
            if (kh.DiemTichLuy >= 0)
            {
                existing.DiemTichLuy = kh.DiemTichLuy;
            }

            // Đồng bộ tên, SĐT & Email sang tài khoản NguoiDung liên kết (nếu có)
            var linkedUser = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.MaKhachHang == existing.MaKhachHang);
            if (linkedUser != null)
            {
                linkedUser.HoTen = existing.HoTen;
                linkedUser.SoDienThoai = existing.SoDienThoai;
                if (!string.IsNullOrWhiteSpace(existing.Email))
                {
                    linkedUser.Email = existing.Email;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> XoaAsync(int id)
        {
            var kh = await _context.KhachHangs.Include(k => k.HoaDons).FirstOrDefaultAsync(k => k.MaKhachHang == id);
            if (kh == null) return false;

            // Nếu khách đã có hóa đơn thì không xóa để bảo toàn chứng từ kế toán
            if (kh.HoaDons != null && kh.HoaDons.Any())
            {
                return false;
            }

            _context.KhachHangs.Remove(kh);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
