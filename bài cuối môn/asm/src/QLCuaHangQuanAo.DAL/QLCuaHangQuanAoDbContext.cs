using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public class QLCuaHangQuanAoDbContext : DbContext
    {
        public QLCuaHangQuanAoDbContext(DbContextOptions<QLCuaHangQuanAoDbContext> options) : base(options)
        {
        }

        public DbSet<VaiTro> VaiTros { get; set; } = null!;
        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!;
        public DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public DbSet<ThuongHieu> ThuongHieus { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<BienTheSanPham> BienTheSanPhams { get; set; } = null!;
        public DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public DbSet<HoaDon> HoaDons { get; set; } = null!;
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Unique Indexes
            modelBuilder.Entity<VaiTro>()
                .HasIndex(v => v.TenVaiTro)
                .IsUnique();

            modelBuilder.Entity<NguoiDung>()
                .HasIndex(u => u.TenDangNhap)
                .IsUnique();

            modelBuilder.Entity<SanPham>()
                .HasIndex(s => s.MaSPCode)
                .IsUnique();

            modelBuilder.Entity<BienTheSanPham>()
                .HasIndex(b => new { b.MaSanPham, b.KichThuoc, b.MauSac })
                .IsUnique();

            modelBuilder.Entity<HoaDon>()
                .HasIndex(h => h.SoHoaDon)
                .IsUnique();

            // Cascade delete on variants when deleting product
            modelBuilder.Entity<SanPham>()
                .HasMany(p => p.BienTheSanPhams)
                .WithOne(b => b.SanPham)
                .HasForeignKey(b => b.MaSanPham)
                .OnDelete(DeleteBehavior.Cascade);

            // Cascade delete on order details when deleting invoice
            modelBuilder.Entity<HoaDon>()
                .HasMany(o => o.ChiTietHoaDons)
                .WithOne(d => d.HoaDon)
                .HasForeignKey(d => d.MaHoaDon)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
