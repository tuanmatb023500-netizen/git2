using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NhanVienController : Controller
    {
        private readonly NguoiDungDAL _nguoiDungDAL;

        public NhanVienController(NguoiDungDAL nguoiDungDAL)
        {
            _nguoiDungDAL = nguoiDungDAL;
        }

        public async Task<IActionResult> Index()
        {
            var dsNguoiDung = await _nguoiDungDAL.LayTatCaAsync();
            ViewBag.VaiTros = new SelectList(await _nguoiDungDAL.LayTatCaVaiTroAsync(), "MaVaiTro", "TenVaiTro");
            return View(dsNguoiDung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(NguoiDung user)
        {
            if (ModelState.IsValid)
            {
                var success = await _nguoiDungDAL.ThemAsync(user);
                if (success)
                {
                    TempData["Success"] = "Thêm tài khoản nhân sự mới thành công!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!";
            }
            else
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin tài khoản hợp lệ!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(NguoiDung user, string? matKhauMoi)
        {
            var success = await _nguoiDungDAL.CapNhatAsync(user, matKhauMoi);
            if (success)
            {
                TempData["Success"] = "Cập nhật thông tin tài khoản thành công!";
            }
            else
            {
                TempData["Error"] = "Cập nhật thông tin thất bại!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KhoaTaiKhoan(int id)
        {
            var ok = await _nguoiDungDAL.KhoaMoKhoaAsync(id);
            if (ok)
            {
                TempData["Success"] = "Đã cập nhật trạng thái hoạt động tài khoản!";
            }
            else
            {
                TempData["Error"] = "Không thể khóa tài khoản quản trị viên (admin) gốc!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var success = await _nguoiDungDAL.XoaAsync(id);
            if (success)
            {
                TempData["Success"] = "Đã xóa tài khoản thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa tài khoản đã lập hóa đơn hoặc tài khoản Admin gốc!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
