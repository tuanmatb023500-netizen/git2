using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class NguoiDungDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public NguoiDungDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        public async Task<NguoiDung?> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            return await _context.NguoiDungs
                .Include(u => u.VaiTro)
                .Include(u => u.KhachHang)
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau && u.TrangThai);
        }

        public async Task<List<NguoiDung>> LayTatCaAsync()
        {
            return await _context.NguoiDungs
                .Include(u => u.VaiTro)
                .Include(u => u.KhachHang)
                .OrderByDescending(u => u.NgayTao)
                .ToListAsync();
        }

        public async Task<NguoiDung?> LayTheoIdAsync(int id)
        {
            return await _context.NguoiDungs
                .Include(u => u.VaiTro)
                .Include(u => u.KhachHang)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == id);
        }

        public async Task<bool> ThemAsync(NguoiDung nguoiDung)
        {
            if (await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == nguoiDung.TenDangNhap))
            {
                return false;
            }
            _context.NguoiDungs.Add(nguoiDung);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CapNhatAsync(NguoiDung nguoiDung, string? matKhauMoi = null)
        {
            var existing = await _context.NguoiDungs.FindAsync(nguoiDung.MaNguoiDung);
            if (existing == null) return false;

            existing.HoTen = nguoiDung.HoTen;
            existing.Email = nguoiDung.Email;
            existing.SoDienThoai = nguoiDung.SoDienThoai;
            if (nguoiDung.MaVaiTro > 0)
            {
                existing.MaVaiTro = nguoiDung.MaVaiTro;
            }
            if (!string.IsNullOrWhiteSpace(matKhauMoi))
            {
                existing.MatKhau = matKhauMoi.Trim();
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DoiMatKhauAsync(int maNguoiDung, string matKhauCu, string matKhauMoi)
        {
            var user = await _context.NguoiDungs.FindAsync(maNguoiDung);
            if (user == null || user.MatKhau != matKhauCu) return false;

            user.MatKhau = matKhauMoi;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> KhoaMoKhoaAsync(int id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null || user.TenDangNhap == "admin") return false;
            user.TrangThai = !user.TrangThai;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> XoaAsync(int id)
        {
            var user = await _context.NguoiDungs
                .Include(u => u.HoaDons)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == id);

            if (user == null || user.TenDangNhap == "admin") return false;
            if (user.HoaDons != null && user.HoaDons.Any()) return false;

            _context.NguoiDungs.Remove(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<VaiTro>> LayTatCaVaiTroAsync()
        {
            return await _context.VaiTros.ToListAsync();
        }
    }
}
