using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLCuaHangQuanAo.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = string.Empty;

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool GhiNho { get; set; }
    }

    public class SanPhamViewModel
    {
        public int MaSanPham { get; set; }

        [Required(ErrorMessage = "Mã sản phẩm không được để trống")]
        [Display(Name = "Mã SP")]
        public string MaSPCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int MaDanhMuc { get; set; }
        public string? TenDanhMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thương hiệu")]
        [Display(Name = "Thương hiệu")]
        public int MaThuongHieu { get; set; }
        public string? TenThuongHieu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá nhập")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá nhập (VNĐ)")]
        public decimal GiaNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá bán (VNĐ)")]
        public decimal GiaBan { get; set; }

        [Display(Name = "Hình ảnh")]
        public string? HinhAnh { get; set; }

        [Display(Name = "Mô tả sản phẩm")]
        public string? MoTa { get; set; }

        [Display(Name = "Trạng thái kinh doanh")]
        public bool TrangThai { get; set; } = true;

        public int TongSoLuongTon { get; set; }

        public List<BienTheSanPham> BienThes { get; set; } = new List<BienTheSanPham>();
    }

    public class CartItemViewModel
    {
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string MaSPCode { get; set; } = string.Empty;
        public string TenSanPham { get; set; } = string.Empty;
        public string? HinhAnh { get; set; }
        public string KichThuoc { get; set; } = string.Empty;
        public string MauSac { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public int SoLuongTon { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;
    }

    public class PosCheckoutViewModel
    {
        public int? MaKhachHang { get; set; }
        public string? TenKhachHangMoi { get; set; }
        public string? SdtKhachHangMoi { get; set; }
        public decimal GiamGia { get; set; }
        public string PhuongThucThanhToan { get; set; } = "Tiền mặt";
        public string? GhiChu { get; set; }
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
    }

    public class DashboardStatsViewModel
    {
        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuThangNay { get; set; }
        public int TongDonHangThang { get; set; }
        public int TongSanPham { get; set; }
        public int TongKhachHang { get; set; }
        public int SanPhamSapHetHang { get; set; }

        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new List<TopSellingProductDto>();
        public List<MonthlyRevenueDto> DoanhThuTheoThang { get; set; } = new List<MonthlyRevenueDto>();
        public List<HoaDon> DonHangGanDay { get; set; } = new List<HoaDon>();
    }

    public class TopSellingProductDto
    {
        public string TenSanPham { get; set; } = string.Empty;
        public string HinhAnh { get; set; } = string.Empty;
        public int DaBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Thang { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Tên đăng nhập từ 4 đến 50 ký tự")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        public string XacNhanMatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại phải gồm đúng 10 chữ số hợp lệ tại Việt Nam (VD: 0912345678)")]
        public string SoDienThoai { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        public string? DiaChi { get; set; }
    }

    public class OnlineCheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        public string HoTenNguoiNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại phải gồm đúng 10 chữ số hợp lệ tại Việt Nam (VD: 0912345678)")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DiaChiGiaoHang { get; set; } = string.Empty;

        public string PhuongThucThanhToan { get; set; } = "COD - Thanh toán khi nhận hàng";
        public string? MaVoucher { get; set; }
        public string? GhiChu { get; set; }
    }
}
