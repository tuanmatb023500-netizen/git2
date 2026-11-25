using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLCuaHangQuanAo.Models
{
    [Table("VaiTro")]
    public class VaiTro
    {
        [Key]
        public int MaVaiTro { get; set; }

        [Required, MaxLength(50)]
        public string TenVaiTro { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? MoTa { get; set; }

        public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
    }

    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string MatKhau { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        public int MaVaiTro { get; set; }

        public int? MaKhachHang { get; set; }

        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [ForeignKey("MaVaiTro")]
        public virtual VaiTro? VaiTro { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }

        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }

    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key]
        public int MaDanhMuc { get; set; }

        [Required, MaxLength(100)]
        public string TenDanhMuc { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? MoTa { get; set; }

        public bool TrangThai { get; set; } = true;

        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }

    [Table("ThuongHieu")]
    public class ThuongHieu
    {
        [Key]
        public int MaThuongHieu { get; set; }

        [Required, MaxLength(100)]
        public string TenThuongHieu { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? XuatXu { get; set; }

        [MaxLength(255)]
        public string? MoTa { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }

    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSanPham { get; set; }

        [Required, MaxLength(30)]
        public string MaSPCode { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string TenSanPham { get; set; } = string.Empty;

        public int MaDanhMuc { get; set; }
        public int MaThuongHieu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaNhap { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaBan { get; set; }

        [MaxLength(500)]
        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }

        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [ForeignKey("MaDanhMuc")]
        public virtual DanhMuc? DanhMuc { get; set; }

        [ForeignKey("MaThuongHieu")]
        public virtual ThuongHieu? ThuongHieu { get; set; }

        public virtual ICollection<BienTheSanPham> BienTheSanPhams { get; set; } = new List<BienTheSanPham>();
    }

    [Table("BienTheSanPham")]
    public class BienTheSanPham
    {
        [Key]
        public int MaBienThe { get; set; }

        public int MaSanPham { get; set; }

        [Required, MaxLength(10)]
        public string KichThuoc { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string MauSac { get; set; } = string.Empty;

        public int SoLuongTon { get; set; } = 0;

        [MaxLength(50)]
        public string? Barcode { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham? SanPham { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }

    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        public int MaKhachHang { get; set; }

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(255)]
        public string? DiaChi { get; set; }

        public int DiemTichLuy { get; set; } = 0;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }

    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public int MaHoaDon { get; set; }

        [Required, MaxLength(30)]
        public string SoHoaDon { get; set; } = string.Empty;

        public int MaNguoiDung { get; set; }

        public int? MaKhachHang { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTienHang { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiamGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongThanhToan { get; set; }

        [MaxLength(50)]
        public string PhuongThucThanhToan { get; set; } = "Tiền mặt";

        [MaxLength(50)]
        public string TrangThai { get; set; } = "Đã thanh toán";

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        [ForeignKey("MaNguoiDung")]
        public virtual NguoiDung? NguoiDung { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }

    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTiet { get; set; }

        public int MaHoaDon { get; set; }

        public int MaBienThe { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaHoaDon")]
        public virtual HoaDon? HoaDon { get; set; }

        [ForeignKey("MaBienThe")]
        public virtual BienTheSanPham? BienTheSanPham { get; set; }
    }
}
