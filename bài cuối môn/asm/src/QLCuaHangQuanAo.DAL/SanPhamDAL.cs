using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class SanPhamDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public SanPhamDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        public async Task<List<SanPhamViewModel>> LayDanhSachSanPhamAsync(string? tuKhoa = null, int? maDanhMuc = null, int? maThuongHieu = null, string? mauSac = null)
        {
            var query = _context.SanPhams
                .AsNoTracking()
                .AsSplitQuery()
                .Include(s => s.DanhMuc)
                .Include(s => s.ThuongHieu)
                .Include(s => s.BienTheSanPhams.OrderBy(b => b.MaBienThe))
                .Where(s => s.TrangThai)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim().ToLower();
                query = query.Where(s =>
                    s.TenSanPham.ToLower().Contains(tuKhoa)
                    || s.MaSPCode.ToLower().Contains(tuKhoa)
                    || s.BienTheSanPhams.Any(b => b.MauSac.ToLower().Contains(tuKhoa) && b.SoLuongTon > 0));
            }

            if (maDanhMuc.HasValue && maDanhMuc.Value > 0)
            {
                query = query.Where(s => s.MaDanhMuc == maDanhMuc.Value);
            }

            if (maThuongHieu.HasValue && maThuongHieu.Value > 0)
            {
                query = query.Where(s => s.MaThuongHieu == maThuongHieu.Value);
            }

            if (!string.IsNullOrWhiteSpace(mauSac))
            {
                string mauFilter = mauSac.Trim().ToLower();
                query = query.Where(s => s.BienTheSanPhams.Any(b => b.MauSac.ToLower() == mauFilter && b.SoLuongTon > 0));
            }

            var list = await query.OrderByDescending(s => s.MaSanPham).ToListAsync();

            return list.Select(s => new SanPhamViewModel
            {
                MaSanPham = s.MaSanPham,
                MaSPCode = s.MaSPCode,
                TenSanPham = s.TenSanPham,
                MaDanhMuc = s.MaDanhMuc,
                TenDanhMuc = s.DanhMuc?.TenDanhMuc,
                MaThuongHieu = s.MaThuongHieu,
                TenThuongHieu = s.ThuongHieu?.TenThuongHieu,
                GiaNhap = s.GiaNhap,
                GiaBan = s.GiaBan,
                HinhAnh = s.HinhAnh,
                MoTa = s.MoTa,
                TrangThai = s.TrangThai,
                TongSoLuongTon = s.BienTheSanPhams.Sum(b => b.SoLuongTon),
                BienThes = s.BienTheSanPhams.ToList()
            }).ToList();
        }

        public async Task<SanPham?> LayTheoIdAsync(int id)
        {
            return await _context.SanPhams
                .AsSplitQuery()
                .Include(s => s.DanhMuc)
                .Include(s => s.ThuongHieu)
                .Include(s => s.BienTheSanPhams.OrderBy(b => b.MaBienThe))
                .FirstOrDefaultAsync(s => s.MaSanPham == id);
        }

        public async Task<bool> ThemSanPhamAsync(SanPham sp, List<BienTheSanPham>? bienThes = null)
        {
            using var trans = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.SanPhams.Add(sp);
                await _context.SaveChangesAsync();

                if (bienThes != null && bienThes.Any())
                {
                    foreach (var bt in bienThes)
                    {
                        bt.MaSanPham = sp.MaSanPham;
                        _context.BienTheSanPhams.Add(bt);
                    }
                    await _context.SaveChangesAsync();
                }

                await trans.CommitAsync();
                return true;
            }
            catch
            {
                await trans.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CapNhatSanPhamAsync(SanPham sp)
        {
            var existing = await _context.SanPhams.FindAsync(sp.MaSanPham);
            if (existing == null) return false;

            existing.TenSanPham = sp.TenSanPham;
            existing.MaDanhMuc = sp.MaDanhMuc;
            existing.MaThuongHieu = sp.MaThuongHieu;
            existing.GiaNhap = sp.GiaNhap;
            existing.GiaBan = sp.GiaBan;
            existing.MoTa = sp.MoTa;
            existing.TrangThai = sp.TrangThai;
            if (!string.IsNullOrEmpty(sp.HinhAnh))
            {
                existing.HinhAnh = sp.HinhAnh;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> XoaSanPhamAsync(int id)
        {
            var (success, _) = await XoaHoacNgungBanAsync(id);
            return success;
        }

        /// <summary>
        /// Xóa cứng nếu sản phẩm chưa từng có hóa đơn; tự động Xóa mềm (TrangThai = false) nếu đã có hóa đơn để không lỗi khóa ngoại và bảo toàn lịch sử bán hàng.
        /// </summary>
        public async Task<(bool Success, bool SoftDeleted)> XoaHoacNgungBanAsync(int id)
        {
            var sp = await _context.SanPhams
                .Include(s => s.BienTheSanPhams)
                .FirstOrDefaultAsync(s => s.MaSanPham == id);
            if (sp == null) return (false, false);

            var variantIds = sp.BienTheSanPhams.Select(b => b.MaBienThe).ToList();
            bool daCoHoaDon = variantIds.Any() && await _context.ChiTietHoaDons.AnyAsync(c => variantIds.Contains(c.MaBienThe));

            if (daCoHoaDon)
            {
                sp.TrangThai = false;
                await _context.SaveChangesAsync();
                return (true, true);
            }

            try
            {
                _context.SanPhams.Remove(sp);
                bool ok = await _context.SaveChangesAsync() > 0;
                return (ok, false);
            }
            catch
            {
                // Dự phòng: nếu vướng ràng buộc khác thì chuyển sang Xóa mềm an toàn
                sp.TrangThai = false;
                await _context.SaveChangesAsync();
                return (true, true);
            }
        }

        // ================= BIẾN THỂ =================
        public async Task<bool> ThemBienTheAsync(BienTheSanPham bt)
        {
            _context.BienTheSanPhams.Add(bt);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CapNhatBienTheAsync(BienTheSanPham bt)
        {
            var existing = await _context.BienTheSanPhams.FindAsync(bt.MaBienThe);
            if (existing == null) return false;

            existing.KichThuoc = bt.KichThuoc;
            existing.MauSac = bt.MauSac;
            existing.SoLuongTon = bt.SoLuongTon < 0 ? 0 : bt.SoLuongTon;
            existing.Barcode = bt.Barcode;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> XoaBienTheAsync(int maBienThe)
        {
            var bt = await _context.BienTheSanPhams.FindAsync(maBienThe);
            if (bt == null) return false;

            if (await _context.ChiTietHoaDons.AnyAsync(c => c.MaBienThe == maBienThe))
            {
                return false;
            }

            try
            {
                _context.BienTheSanPhams.Remove(bt);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<BienTheSanPham?> LayBienTheTheoIdAsync(int maBienThe)
        {
            return await _context.BienTheSanPhams
                .Include(b => b.SanPham)
                .FirstOrDefaultAsync(b => b.MaBienThe == maBienThe);
        }

        public async Task<BienTheSanPham?> LayBienTheTheoBarcodeAsync(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return null;
            barcode = barcode.Trim();
            return await _context.BienTheSanPhams
                .Include(b => b.SanPham)
                .FirstOrDefaultAsync(b => b.Barcode == barcode && b.SanPham != null && b.SanPham.TrangThai);
        }

        public async Task<bool> NhapKhoNhanhAsync(int maBienThe, int soLuongThem)
        {
            if (soLuongThem <= 0) return false;
            var bt = await _context.BienTheSanPhams.FindAsync(maBienThe);
            if (bt == null) return false;
            bt.SoLuongTon += soLuongThem;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
