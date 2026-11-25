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
            var dm = await _context.DanhMucs.FindAsync(id);
            if (dm == null) return false;
            _context.DanhMucs.Remove(dm);
            return await _context.SaveChangesAsync() > 0;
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
            var th = await _context.ThuongHieus.FindAsync(id);
            if (th == null) return false;
            _context.ThuongHieus.Remove(th);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
