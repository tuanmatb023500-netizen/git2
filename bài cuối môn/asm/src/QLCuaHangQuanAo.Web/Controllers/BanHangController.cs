using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin,NhanVien")]
    public class BanHangController : Controller
    {
        private readonly SanPhamDAL _sanPhamDAL;
        private readonly BanHangDAL _banHangDAL;
        private readonly KhachHangDAL _khachHangDAL;
        private readonly DanhMucDAL _danhMucDAL;
        private const string SESSION_CART_KEY = "POS_CART_ITEMS";

        public BanHangController(SanPhamDAL sanPhamDAL, BanHangDAL banHangDAL, KhachHangDAL khachHangDAL, DanhMucDAL danhMucDAL)
        {
            _sanPhamDAL = sanPhamDAL;
            _banHangDAL = banHangDAL;
            _khachHangDAL = khachHangDAL;
            _danhMucDAL = danhMucDAL;
        }

        // Màn hình POS Bán hàng tại quầy (Dành cho Admin, Nhân viên thu ngân)
        public async Task<IActionResult> Index(string? tuKhoa, int? maDanhMuc)
        {
            var dsSanPham = (await _sanPhamDAL.LayDanhSachSanPhamAsync(tuKhoa, maDanhMuc))
                .Where(x => x.TrangThai)
                .ToList();
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.KhachHangs = await _khachHangDAL.LayTatCaAsync();
            ViewBag.DanhMucs = await _danhMucDAL.LayTatCaDanhMucAsync();
            return View(dsSanPham);
        }

        // Lấy danh sách item giỏ hàng từ Session
        [HttpGet]
        public IActionResult LayGioHang()
        {
            var cart = GetCartFromSession();
            decimal tongTien = cart.Sum(c => c.ThanhTien);
            int tongSoLuong = cart.Sum(c => c.SoLuong);
            return Json(new { success = true, items = cart, tongTien, tongSoLuong });
        }

        // Thêm mặt hàng vào giỏ hàng bằng quét mã vạch Barcode (Chuẩn KiotViet / Sapo POS)
        [HttpPost]
        public async Task<IActionResult> ThemBangBarcode(string barcode)
        {
            var bienThe = await _sanPhamDAL.LayBienTheTheoBarcodeAsync(barcode);
            if (bienThe == null)
            {
                return Json(new { success = false, message = $"Không tìm thấy sản phẩm đang kinh doanh có mã vạch '{barcode}'!" });
            }
            return await ThemVaoGioHang(bienThe.MaBienThe, 1);
        }

        // Thêm mặt hàng vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> ThemVaoGioHang(int maBienThe, int soLuong = 1)
        {
            if (soLuong <= 0)
            {
                return Json(new { success = false, message = "Số lượng thêm vào đơn phải lớn hơn 0!" });
            }
            var bienThe = await _sanPhamDAL.LayBienTheTheoIdAsync(maBienThe);
            if (bienThe == null || bienThe.SanPham == null || !bienThe.SanPham.TrangThai)
            {
                return Json(new { success = false, message = "Sản phẩm hoặc phân loại này không còn kinh doanh!" });
            }

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(c => c.MaBienThe == maBienThe);

            int currentQtyInCart = existingItem != null ? existingItem.SoLuong : 0;
            if (currentQtyInCart + soLuong > bienThe.SoLuongTon)
            {
                return Json(new { success = false, message = $"Số lượng trong kho chỉ còn {bienThe.SoLuongTon} cái!" });
            }

            if (existingItem != null)
            {
                existingItem.SoLuong += soLuong;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    MaBienThe = bienThe.MaBienThe,
                    MaSanPham = bienThe.MaSanPham,
                    MaSPCode = bienThe.SanPham.MaSPCode,
                    TenSanPham = bienThe.SanPham.TenSanPham,
                    HinhAnh = bienThe.SanPham.HinhAnh ?? "/images/products/default.jpg",
                    KichThuoc = bienThe.KichThuoc,
                    MauSac = bienThe.MauSac,
                    DonGia = bienThe.SanPham.GiaBan,
                    SoLuong = soLuong,
                    SoLuongTon = bienThe.SoLuongTon
                });
            }

            SaveCartToSession(cart);
            decimal tongTien = cart.Sum(c => c.ThanhTien);
            int tongSoLuong = cart.Sum(c => c.SoLuong);
            return Json(new { success = true, message = "Đã thêm sản phẩm vào giỏ hàng!", items = cart, tongTien, tongSoLuong });
        }

        // Cập nhật số lượng
        [HttpPost]
        public async Task<IActionResult> CapNhatSoLuong(int maBienThe, int soLuong)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(c => c.MaBienThe == maBienThe);
            if (item == null)
            {
                return Json(new { success = false, message = "Sản phẩm không có trong đơn!" });
            }

            if (soLuong <= 0)
            {
                cart.Remove(item);
            }
            else
            {
                var bienThe = await _sanPhamDAL.LayBienTheTheoIdAsync(maBienThe);
                if (bienThe != null && soLuong > bienThe.SoLuongTon)
                {
                    return Json(new { success = false, message = $"Kho chỉ còn {bienThe.SoLuongTon} cái!" });
                }
                item.SoLuong = soLuong;
            }

            SaveCartToSession(cart);
            decimal tongTien = cart.Sum(c => c.ThanhTien);
            int tongSoLuong = cart.Sum(c => c.SoLuong);
            return Json(new { success = true, items = cart, tongTien, tongSoLuong });
        }

        // Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        public IActionResult XoaKhoiGioHang(int maBienThe)
        {
            var cart = GetCartFromSession();
            cart.RemoveAll(c => c.MaBienThe == maBienThe);
            SaveCartToSession(cart);
            decimal tongTien = cart.Sum(c => c.ThanhTien);
            int tongSoLuong = cart.Sum(c => c.SoLuong);
            return Json(new { success = true, items = cart, tongTien, tongSoLuong });
        }

        // Xóa sạch giỏ hàng
        [HttpPost]
        public IActionResult XoaToanBoGioHang()
        {
            HttpContext.Session.Remove(SESSION_CART_KEY);
            return Json(new { success = true });
        }

        // Thanh toán hóa đơn (Checkout)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToan(PosCheckoutViewModel model)
        {
            var cart = GetCartFromSession();
            if (!cart.Any())
            {
                return Json(new { success = false, message = "Đơn hàng đang trống, vui lòng chọn ít nhất 1 sản phẩm!" });
            }

            // Lấy ID người dùng đang đăng nhập
            string? userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out int uid) ? uid : 1;

            // Xử lý tạo nhanh khách hàng nếu nhập thông tin mới hoặc lấy từ tài khoản Khách hàng đang đăng nhập
            int? maKhachHang = model.MaKhachHang;
            if (!maKhachHang.HasValue || maKhachHang.Value <= 0)
            {
                string? claimKhId = User.FindFirstValue("MaKhachHang");
                if (int.TryParse(claimKhId, out int khId) && khId > 0)
                {
                    maKhachHang = khId;
                }
                else if (!string.IsNullOrWhiteSpace(model.SdtKhachHangMoi))
                {
                    var newCustomer = await _khachHangDAL.ThemHoacLayKhachHangAsync(
                        string.IsNullOrWhiteSpace(model.TenKhachHangMoi) ? "Khách lẻ" : model.TenKhachHangMoi.Trim(),
                        model.SdtKhachHangMoi.Trim());
                    maKhachHang = newCustomer.MaKhachHang;
                }
            }

            // Đồng bộ lại giá bán & tồn kho mới nhất từ CSDL (chống lệch giá / bán âm kho)
            foreach (var item in cart)
            {
                var bt = await _sanPhamDAL.LayBienTheTheoIdAsync(item.MaBienThe);
                if (bt == null || bt.SanPham == null || !bt.SanPham.TrangThai || bt.SoLuongTon < item.SoLuong)
                {
                    return Json(new { success = false, message = $"Sản phẩm '{item.TenSanPham}' (Size {item.KichThuoc} - {item.MauSac}) đã thay đổi tồn kho hoặc ngừng kinh doanh!" });
                }
                item.DonGia = bt.SanPham.GiaBan;
                item.SoLuongTon = bt.SoLuongTon;
            }

            decimal tongTienHang = cart.Sum(c => c.ThanhTien);
            decimal giamGiaHopLe = Math.Clamp(model.GiamGia, 0m, tongTienHang);

            var result = await _banHangDAL.TaoHoaDonAsync(
                userId,
                maKhachHang,
                giamGiaHopLe,
                model.PhuongThucThanhToan,
                model.GhiChu,
                cart);

            if (result.Success && result.Invoice != null)
            {
                // Xóa giỏ hàng sau khi thanh toán thành công
                HttpContext.Session.Remove(SESSION_CART_KEY);
                return Json(new { success = true, message = result.Message, maHoaDon = result.Invoice.MaHoaDon, soHoaDon = result.Invoice.SoHoaDon });
            }

            return Json(new { success = false, message = result.Message });
        }

        // Helper Session
        private List<CartItemViewModel> GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(SESSION_CART_KEY);
            if (string.IsNullOrEmpty(json))
            {
                return new List<CartItemViewModel>();
            }
            return JsonSerializer.Deserialize<List<CartItemViewModel>>(json) ?? new List<CartItemViewModel>();
        }

        private void SaveCartToSession(List<CartItemViewModel> cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(SESSION_CART_KEY, json);
        }
    }
}
