using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize]
    public class SanPhamController : Controller
    {
        private readonly SanPhamDAL _sanPhamDAL;
        private readonly DanhMucDAL _danhMucDAL;
        private readonly IWebHostEnvironment _env;

        public SanPhamController(SanPhamDAL sanPhamDAL, DanhMucDAL danhMucDAL, IWebHostEnvironment env)
        {
            _sanPhamDAL = sanPhamDAL;
            _danhMucDAL = danhMucDAL;
            _env = env;
        }

        public async Task<IActionResult> Index(string? tuKhoa, int? maDanhMuc, int? maThuongHieu)
        {
            var danhMucs = await _danhMucDAL.LayTatCaDanhMucAsync();
            var thuongHieus = await _danhMucDAL.LayTatCaThuongHieuAsync();
            var sanPhams = await _sanPhamDAL.LayDanhSachSanPhamAsync(tuKhoa, maDanhMuc, maThuongHieu);

            ViewBag.DanhMucs = new SelectList(danhMucs, "MaDanhMuc", "TenDanhMuc", maDanhMuc);
            ViewBag.ThuongHieus = new SelectList(thuongHieus, "MaThuongHieu", "TenThuongHieu", maThuongHieu);
            ViewBag.TuKhoa = tuKhoa;

            return View(sanPhams);
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpGet]
        public async Task<IActionResult> TaoMoi()
        {
            ViewBag.DanhMucs = new SelectList(await _danhMucDAL.LayTatCaDanhMucAsync(), "MaDanhMuc", "TenDanhMuc");
            ViewBag.ThuongHieus = new SelectList(await _danhMucDAL.LayTatCaThuongHieuAsync(), "MaThuongHieu", "TenThuongHieu");
            return View();
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(SanPham sp, IFormFile? fileHinhAnh, string? sizes, string? colors, int? initialStock)
        {
            if (ModelState.IsValid)
            {
                if (fileHinhAnh != null && fileHinhAnh.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fileHinhAnh.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileHinhAnh.CopyToAsync(fileStream);
                    }
                    sp.HinhAnh = "/images/products/" + uniqueFileName;
                }
                else
                {
                    sp.HinhAnh = "/images/products/default.jpg";
                }

                var bienTheList = new List<BienTheSanPham>();
                var arrSizes = (sizes ?? "S,M,L,XL").Split(',', StringSplitOptions.RemoveEmptyEntries);
                var arrColors = (colors ?? "Trắng,Đen").Split(',', StringSplitOptions.RemoveEmptyEntries);
                int stockPerVariant = initialStock ?? 20;

                int seq = 1;
                foreach (var size in arrSizes)
                {
                    foreach (var color in arrColors)
                    {
                        bienTheList.Add(new BienTheSanPham
                        {
                            KichThuoc = size.Trim().ToUpper(),
                            MauSac = color.Trim(),
                            SoLuongTon = stockPerVariant,
                            Barcode = $"{sp.MaSPCode}-{seq++:D2}"
                        });
                    }
                }

                var success = await _sanPhamDAL.ThemSanPhamAsync(sp, bienTheList);
                if (success)
                {
                    TempData["Success"] = "Thêm sản phẩm quần áo mới thành công cùng các biến thể!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Lỗi khi lưu sản phẩm vào cơ sở dữ liệu. Vui lòng kiểm tra mã sản phẩm có bị trùng không.");
            }

            ViewBag.DanhMucs = new SelectList(await _danhMucDAL.LayTatCaDanhMucAsync(), "MaDanhMuc", "TenDanhMuc", sp.MaDanhMuc);
            ViewBag.ThuongHieus = new SelectList(await _danhMucDAL.LayTatCaThuongHieuAsync(), "MaThuongHieu", "TenThuongHieu", sp.MaThuongHieu);
            return View(sp);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sp = await _sanPhamDAL.LayTheoIdAsync(id);
            if (sp == null) return NotFound();
            return View(sp);
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var sp = await _sanPhamDAL.LayTheoIdAsync(id);
            if (sp == null) return NotFound();

            ViewBag.DanhMucs = new SelectList(await _danhMucDAL.LayTatCaDanhMucAsync(), "MaDanhMuc", "TenDanhMuc", sp.MaDanhMuc);
            ViewBag.ThuongHieus = new SelectList(await _danhMucDAL.LayTatCaThuongHieuAsync(), "MaThuongHieu", "TenThuongHieu", sp.MaThuongHieu);
            return View(sp);
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(int id, SanPham sp, IFormFile? fileHinhAnh)
        {
            if (id != sp.MaSanPham) return BadRequest();

            if (ModelState.IsValid)
            {
                if (fileHinhAnh != null && fileHinhAnh.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fileHinhAnh.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileHinhAnh.CopyToAsync(fileStream);
                    }
                    sp.HinhAnh = "/images/products/" + uniqueFileName;
                }

                var success = await _sanPhamDAL.CapNhatSanPhamAsync(sp);
                if (success)
                {
                    TempData["Success"] = "Cập nhật thông tin sản phẩm thành công!";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.DanhMucs = new SelectList(await _danhMucDAL.LayTatCaDanhMucAsync(), "MaDanhMuc", "TenDanhMuc", sp.MaDanhMuc);
            ViewBag.ThuongHieus = new SelectList(await _danhMucDAL.LayTatCaThuongHieuAsync(), "MaThuongHieu", "TenThuongHieu", sp.MaThuongHieu);
            return View(sp);
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var success = await _sanPhamDAL.XoaSanPhamAsync(id);
            if (success)
            {
                TempData["Success"] = "Xóa sản phẩm thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa sản phẩm do đã có đơn hàng phát sinh!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ================= QUẢN LÝ BIẾN THỂ SIZE / MÀU / TỒN KHO =================
        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemBienThe(BienTheSanPham bt)
        {
            if (ModelState.IsValid)
            {
                await _sanPhamDAL.ThemBienTheAsync(bt);
                TempData["Success"] = "Thêm biến thể kích thước / màu sắc mới thành công!";
            }
            return RedirectToAction(nameof(ChiTiet), new { id = bt.MaSanPham });
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatBienThe(BienTheSanPham bt)
        {
            await _sanPhamDAL.CapNhatBienTheAsync(bt);
            TempData["Success"] = "Đã cập nhật biến thể và số lượng tồn kho thành công!";
            return RedirectToAction(nameof(ChiTiet), new { id = bt.MaSanPham });
        }

        [Authorize(Roles = "Admin,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaBienThe(int maBienThe, int maSanPham)
        {
            await _sanPhamDAL.XoaBienTheAsync(maBienThe);
            TempData["Success"] = "Xóa biến thể thành công!";
            return RedirectToAction(nameof(ChiTiet), new { id = maSanPham });
        }
    }
}
