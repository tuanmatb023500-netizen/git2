using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin,NhanVien")]
    public class KhachHangController : Controller
    {
        private readonly KhachHangDAL _khachHangDAL;

        public KhachHangController(KhachHangDAL khachHangDAL)
        {
            _khachHangDAL = khachHangDAL;
        }

        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var dsKhachHang = await _khachHangDAL.LayTatCaAsync(tuKhoa);
            ViewBag.TuKhoa = tuKhoa;
            return View(dsKhachHang);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var kh = await _khachHangDAL.LayTheoIdAsync(id);
            if (kh == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin khách hàng!";
                return RedirectToAction(nameof(Index));
            }
            return View(kh);
        }

        // ================= CRUD THAO TÁC =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                kh.SoDienThoai = kh.SoDienThoai.Trim();
                if (!NguoiDungDAL.LaSoDienThoaiHopLe(kh.SoDienThoai))
                {
                    TempData["Error"] = "Số điện thoại không hợp lệ! Vui lòng nhập đúng 10 chữ số di động Việt Nam (VD: 0912345678).";
                    return RedirectToAction(nameof(Index));
                }
                var existed = await _khachHangDAL.LayTheoSoDienThoaiAsync(kh.SoDienThoai);
                if (existed != null)
                {
                    TempData["Error"] = $"Số điện thoại {kh.SoDienThoai} đã được đăng ký cho khách hàng '{existed.HoTen}'!";
                    return RedirectToAction(nameof(Index));
                }
                if (!string.IsNullOrWhiteSpace(kh.Email))
                {
                    kh.Email = kh.Email.Trim();
                    if (!NguoiDungDAL.LaEmailHopLe(kh.Email))
                    {
                        TempData["Error"] = "Định dạng Email không hợp lệ! Vui lòng kiểm tra lại (VD: ten@gmail.com).";
                        return RedirectToAction(nameof(Index));
                    }
                    var emailExisted = await _khachHangDAL.LayTheoEmailAsync(kh.Email);
                    if (emailExisted != null)
                    {
                        TempData["Error"] = $"Email {kh.Email} đã thuộc về khách hàng '{emailExisted.HoTen}'!";
                        return RedirectToAction(nameof(Index));
                    }
                }

                await _khachHangDAL.ThemAsync(kh);
                TempData["Success"] = "Thêm mới hồ sơ khách hàng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(KhachHang kh, string? returnTo = null)
        {
            string redirectAction = string.Equals(returnTo, "Index", System.StringComparison.OrdinalIgnoreCase)
                ? nameof(Index)
                : nameof(ChiTiet);

            if (ModelState.IsValid)
            {
                kh.SoDienThoai = kh.SoDienThoai.Trim();
                if (!NguoiDungDAL.LaSoDienThoaiHopLe(kh.SoDienThoai))
                {
                    TempData["Error"] = "Số điện thoại không hợp lệ! Vui lòng nhập đúng 10 chữ số di động Việt Nam (VD: 0912345678).";
                    return redirectAction == nameof(Index) ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
                }
                var existed = await _khachHangDAL.LayTheoSoDienThoaiAsync(kh.SoDienThoai);
                if (existed != null && existed.MaKhachHang != kh.MaKhachHang)
                {
                    TempData["Error"] = $"Số điện thoại {kh.SoDienThoai} đã thuộc về khách hàng '{existed.HoTen}'!";
                    return redirectAction == nameof(Index) ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
                }
                if (!string.IsNullOrWhiteSpace(kh.Email))
                {
                    kh.Email = kh.Email.Trim();
                    if (!NguoiDungDAL.LaEmailHopLe(kh.Email))
                    {
                        TempData["Error"] = "Định dạng Email không hợp lệ! Vui lòng kiểm tra lại (VD: ten@gmail.com).";
                        return redirectAction == nameof(Index) ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
                    }
                    var emailExisted = await _khachHangDAL.LayTheoEmailAsync(kh.Email);
                    if (emailExisted != null && emailExisted.MaKhachHang != kh.MaKhachHang)
                    {
                        TempData["Error"] = $"Email {kh.Email} đã thuộc về khách hàng '{emailExisted.HoTen}'!";
                        return redirectAction == nameof(Index) ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
                    }
                }
                var success = await _khachHangDAL.CapNhatAsync(kh);
                if (success)
                {
                    TempData["Success"] = "Cập nhật hồ sơ khách hàng thành công!";
                }
                else
                {
                    TempData["Error"] = "Cập nhật thất bại. Vui lòng kiểm tra lại!";
                }
            }

            return redirectAction == nameof(Index) ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var success = await _khachHangDAL.XoaAsync(id);
            if (success)
            {
                TempData["Success"] = "Đã xóa khách hàng thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa khách hàng đã có lịch sử hóa đơn mua hàng!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
