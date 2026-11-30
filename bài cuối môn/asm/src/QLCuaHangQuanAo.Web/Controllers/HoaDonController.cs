using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize]
    public class HoaDonController : Controller
    {
        private readonly BanHangDAL _banHangDAL;

        public HoaDonController(BanHangDAL banHangDAL)
        {
            _banHangDAL = banHangDAL;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
        {
            var dsHoaDon = await _banHangDAL.LayDanhSachHoaDonAsync(tuNgay, denNgay, tuKhoa);
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.TuKhoa = tuKhoa;
            return View(dsHoaDon);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var hoaDon = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hoaDon == null)
            {
                return NotFound();
            }
            return View(hoaDon);
        }

        public async Task<IActionResult> InHoaDon(int id)
        {
            var hoaDon = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hoaDon == null)
            {
                return NotFound();
            }
            return View(hoaDon);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyHoaDon(int id, string? lyDo)
        {
            var (success, message) = await _banHangDAL.HuyHoaDonAsync(id, lyDo);
            if (success)
            {
                TempData["Success"] = message;
            }
            else
            {
                TempData["Error"] = message;
            }
            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
