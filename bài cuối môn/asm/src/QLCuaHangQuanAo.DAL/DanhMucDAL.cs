using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class DanhMucDAL
    {
        private readonly QLCuaHangQuanAoDbContext _context;

        public DanhMucDAL(QLCuaHangQuanAoDbContext context)
        {
            _context = context;
        }

        // ================= DANH MỤC =================
        public async Task<List<DanhMuc>> LayTatCaDanhMucAsync()
        {
            return await _context.DanhMucs
                .Include(d => d.SanPhams)
                .Where(d => d.TrangThai)
                .OrderBy(d => d.TenDanhMuc)
                .ToListAsync();
        }

        public async Task<DanhMuc?> LayDanhMucTheoIdAsync(int id)
        {
            return await _context.DanhMucs.FindAsync(id);
        }

        public async Task<bool> ThemDanhMucAsync(DanhMuc dm)
        {
            _context.DanhMucs.Add(dm);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CapNhatDanhMucAsync(DanhMuc dm)
        {
            _context.DanhMucs.Update(dm);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> XoaDanhMucAsync(int id)
        {
            var dm = await _context.DanhMucs
                .Include(d => d.SanPhams)
                .FirstOrDefaultAsync(d => d.MaDanhMuc == id);
            if (dm == null) return false;

            if (dm.SanPhams != null && dm.SanPhams.Any())
            {
                // Xóa mềm danh mục + ngừng bán các SP thuộc danh mục để không lỗi khóa ngoại SQL
                dm.TrangThai = false;
                foreach (var sp in dm.SanPhams)
                {
                    sp.TrangThai = false;
                }
                await _context.SaveChangesAsync();
                return true;
            }

            try
            {
                _context.DanhMucs.Remove(dm);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                dm.TrangThai = false;
                await _context.SaveChangesAsync();
                return true;
            }
        }

        // ================= THƯƠNG HIỆU =================
        public async Task<List<ThuongHieu>> LayTatCaThuongHieuAsync()
        {
            return await _context.ThuongHieus
                .Include(t => t.SanPhams)
                .OrderBy(t => t.TenThuongHieu)
                .ToListAsync();
        }

        public async Task<ThuongHieu?> LayThuongHieuTheoIdAsync(int id)
        {
            return await _context.ThuongHieus.FindAsync(id);
        }

        public async Task<bool> ThemThuongHieuAsync(ThuongHieu th)
        {
            _context.ThuongHieus.Add(th);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CapNhatThuongHieuAsync(ThuongHieu th)
        {
            _context.ThuongHieus.Update(th);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> XoaThuongHieuAsync(int id)
        {
            var th = await _context.ThuongHieus.Include(t => t.SanPhams).FirstOrDefaultAsync(t => t.MaThuongHieu == id);
            if (th == null) return false;
            if (th.SanPhams != null && th.SanPhams.Any()) return false;
            try
            {
                _context.ThuongHieus.Remove(th);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
