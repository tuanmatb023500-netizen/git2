using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin,QuanLyKho")]
    public class DanhMucController : Controller
    {
        private readonly DanhMucDAL _danhMucDAL;

        public DanhMucController(DanhMucDAL danhMucDAL)
        {
            _danhMucDAL = danhMucDAL;
        }

        public async Task<IActionResult> Index()
        {
            var dsDanhMuc = await _danhMucDAL.LayTatCaDanhMucAsync();
            var dsThuongHieu = await _danhMucDAL.LayTatCaThuongHieuAsync();
            ViewBag.ThuongHieus = dsThuongHieu;
            return View(dsDanhMuc);
        }

        // ================= CRUD DANH MỤC =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDanhMuc(DanhMuc dm)
        {
            if (ModelState.IsValid)
            {
                await _danhMucDAL.ThemDanhMucAsync(dm);
                TempData["Success"] = "Thêm danh mục mới thành công!";
            }
            else
            {
                TempData["Error"] = "Tên danh mục không hợp lệ, vui lòng kiểm tra lại!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaDanhMuc(DanhMuc dm)
        {
            if (ModelState.IsValid)
            {
                await _danhMucDAL.CapNhatDanhMucAsync(dm);
                TempData["Success"] = "Cập nhật danh mục thành công!";
            }
            else
            {
                TempData["Error"] = "Dữ liệu danh mục không hợp lệ!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaDanhMuc(int id)
        {
            var result = await _danhMucDAL.XoaDanhMucAsync(id);
            if (result)
            {
                TempData["Success"] = "Xóa danh mục thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa danh mục này (đang có sản phẩm thuộc danh mục)!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ================= CRUD THƯƠNG HIỆU =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoThuongHieu(ThuongHieu th)
        {
            if (ModelState.IsValid)
            {
                await _danhMucDAL.ThemThuongHieuAsync(th);
                TempData["Success"] = "Thêm thương hiệu mới thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaThuongHieu(ThuongHieu th)
        {
            if (ModelState.IsValid)
            {
                await _danhMucDAL.CapNhatThuongHieuAsync(th);
                TempData["Success"] = "Cập nhật thương hiệu thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaThuongHieu(int id)
        {
            var result = await _danhMucDAL.XoaThuongHieuAsync(id);
            if (result)
            {
                TempData["Success"] = "Xóa thương hiệu thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa thương hiệu này (đang có sản phẩm thuộc thương hiệu)!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
