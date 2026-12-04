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
                var existed = await _khachHangDAL.LayTheoSoDienThoaiAsync(kh.SoDienThoai);
                if (existed != null)
                {
                    TempData["Error"] = $"Số điện thoại {kh.SoDienThoai} đã được đăng ký cho khách hàng '{existed.HoTen}'!";
                    return RedirectToAction(nameof(Index));
                }

                await _khachHangDAL.ThemAsync(kh);
                TempData["Success"] = "Thêm mới hồ sơ khách hàng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                var success = await _khachHangDAL.CapNhatAsync(kh);
                if (success)
                {
                    TempData["Success"] = "Cập nhật thông tin khách hàng thành công!";
                }
                else
                {
                    TempData["Error"] = "Cập nhật thất bại. Vui lòng kiểm tra lại!";
                }
            }

            return RedirectToAction(nameof(ChiTiet), new { id = kh.MaKhachHang });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatVip(int maKhachHang, int diemTichLuy)
        {
            if (diemTichLuy < 0) diemTichLuy = 0;
            var kh = await _khachHangDAL.LayTheoIdAsync(maKhachHang);
            if (kh == null)
            {
                TempData["Error"] = "Không tìm thấy khách hàng!";
                return RedirectToAction(nameof(Index));
            }

            kh.DiemTichLuy = diemTichLuy;
            await _khachHangDAL.CapNhatAsync(kh);

            string hangVip = diemTichLuy >= 400 ? "VIP Kim Cương (-10%)"
                           : diemTichLuy >= 200 ? "VIP Vàng (-5%)"
                           : diemTichLuy >= 100 ? "VIP Bạc (-3%)"
                           : "Thành viên";
            TempData["Success"] = $"Đã cập nhật hạng '{hangVip}' ({diemTichLuy} điểm) cho khách hàng {kh.HoTen}!";
            return RedirectToAction(nameof(Index));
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
