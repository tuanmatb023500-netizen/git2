using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class NguoiDungDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;
        private static readonly Regex VnPhoneRegex = new(@"^0(3|5|7|8|9)\d{8}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static bool LaSoDienThoaiHopLe(string? sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return false;
            return VnPhoneRegex.IsMatch(sdt.Trim());
        }

        public static bool LaEmailHopLe(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return EmailRegex.IsMatch(email.Trim());
        }

        public async Task<bool> KiemTraTrungSoDienThoaiAsync(string sdt, int? excludeUserId = null)
        {
            sdt = sdt.Trim();
            return await _context.NguoiDungs.AnyAsync(u =>
                u.SoDienThoai == sdt && (!excludeUserId.HasValue || u.MaNguoiDung != excludeUserId.Value));
        }

        public async Task<bool> KiemTraTrungEmailAsync(string email, int? excludeUserId = null)
        {
            string normalized = email.Trim().ToLower();
            return await _context.NguoiDungs.AnyAsync(u =>
                u.Email != null && u.Email.ToLower() == normalized && (!excludeUserId.HasValue || u.MaNguoiDung != excludeUserId.Value));
        }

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
            nguoiDung.TenDangNhap = nguoiDung.TenDangNhap.Trim();
            if (!string.IsNullOrWhiteSpace(nguoiDung.SoDienThoai))
            {
                nguoiDung.SoDienThoai = nguoiDung.SoDienThoai.Trim();
                if (!LaSoDienThoaiHopLe(nguoiDung.SoDienThoai)) return false;
                if (await KiemTraTrungSoDienThoaiAsync(nguoiDung.SoDienThoai)) return false;
            }
            if (!string.IsNullOrWhiteSpace(nguoiDung.Email))
            {
                nguoiDung.Email = nguoiDung.Email.Trim();
                if (!LaEmailHopLe(nguoiDung.Email)) return false;
                if (await KiemTraTrungEmailAsync(nguoiDung.Email)) return false;
            }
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

            if (!string.IsNullOrWhiteSpace(nguoiDung.SoDienThoai))
            {
                string sdt = nguoiDung.SoDienThoai.Trim();
                if (!LaSoDienThoaiHopLe(sdt)) return false;
                if (await KiemTraTrungSoDienThoaiAsync(sdt, nguoiDung.MaNguoiDung)) return false;
                existing.SoDienThoai = sdt;
            }
            else
            {
                existing.SoDienThoai = nguoiDung.SoDienThoai;
            }

            if (!string.IsNullOrWhiteSpace(nguoiDung.Email))
            {
                string em = nguoiDung.Email.Trim();
                if (!LaEmailHopLe(em)) return false;
                if (await KiemTraTrungEmailAsync(em, nguoiDung.MaNguoiDung)) return false;
                existing.Email = em;
            }
            else
            {
                existing.Email = nguoiDung.Email;
            }

            existing.HoTen = nguoiDung.HoTen;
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

        public async Task<int> LayAdminMacDinhIdAsync()
        {
            var admin = await _context.NguoiDungs
                .Include(u => u.VaiTro)
                .FirstOrDefaultAsync(u => u.TrangThai && (u.TenDangNhap == "admin" || (u.VaiTro != null && u.VaiTro.TenVaiTro == "Admin")));
            if (admin != null) return admin.MaNguoiDung;

            var anyUser = await _context.NguoiDungs.FirstOrDefaultAsync();
            return anyUser?.MaNguoiDung ?? 1;
        }

        public async Task<(bool Success, string Message, NguoiDung? User)> DangKyKhachHangAsync(
            string tenDangNhap,
            string matKhau,
            string hoTen,
            string soDienThoai,
            string? email,
            string? diaChi)
        {
            tenDangNhap = tenDangNhap.Trim();
            soDienThoai = soDienThoai.Trim();

            if (!LaSoDienThoaiHopLe(soDienThoai))
            {
                return (false, "Số điện thoại không hợp lệ! Vui lòng nhập đúng 10 chữ số di động Việt Nam (đầu số 03, 05, 07, 08, 09).", null);
            }

            if (await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == tenDangNhap))
            {
                return (false, "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!", null);
            }

            if (await KiemTraTrungSoDienThoaiAsync(soDienThoai))
            {
                return (false, $"Số điện thoại {soDienThoai} đã được đăng ký cho tài khoản khác! Vui lòng dùng số điện thoại khác hoặc đăng nhập.", null);
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                string emailTrim = email.Trim();
                if (!LaEmailHopLe(emailTrim))
                {
                    return (false, "Định dạng Email không hợp lệ! Vui lòng kiểm tra lại (VD: ten@gmail.com).", null);
                }
                if (await KiemTraTrungEmailAsync(emailTrim))
                {
                    return (false, $"Email {emailTrim} đã được gắn với một tài khoản khác! Mỗi tài khoản chỉ được sử dụng 1 Email duy nhất.", null);
                }
            }

            // Đảm bảo có vai trò KhachHang trong CSDL
            var roleKh = await _context.VaiTros.FirstOrDefaultAsync(v => v.TenVaiTro == "KhachHang");
            if (roleKh == null)
            {
                roleKh = new VaiTro
                {
                    TenVaiTro = "KhachHang",
                    MoTa = "Khách hàng mua sắm trực tuyến"
                };
                _context.VaiTros.Add(roleKh);
                await _context.SaveChangesAsync();
            }

            // Tìm hoặc tạo hồ sơ KhachHang theo SĐT
            var khach = await _context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == soDienThoai);
            if (khach == null)
            {
                khach = new KhachHang
                {
                    HoTen = hoTen.Trim(),
                    SoDienThoai = soDienThoai,
                    Email = email?.Trim(),
                    DiaChi = diaChi?.Trim(),
                    DiemTichLuy = 0,
                    NgayTao = System.DateTime.Now
                };
                _context.KhachHangs.Add(khach);
                await _context.SaveChangesAsync();
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(diaChi)) khach.DiaChi = diaChi.Trim();
                if (!string.IsNullOrWhiteSpace(email)) khach.Email = email.Trim();
            }

            var user = new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau,
                HoTen = hoTen.Trim(),
                Email = email?.Trim(),
                SoDienThoai = soDienThoai,
                MaVaiTro = roleKh.MaVaiTro,
                MaKhachHang = khach.MaKhachHang,
                TrangThai = true,
                NgayTao = System.DateTime.Now
            };

            _context.NguoiDungs.Add(user);
            await _context.SaveChangesAsync();

            user.VaiTro = roleKh;
            user.KhachHang = khach;
            return (true, "Đăng ký tài khoản thành công!", user);
        }
    }
}
