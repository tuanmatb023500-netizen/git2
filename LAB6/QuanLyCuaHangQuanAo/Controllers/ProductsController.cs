using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyCuaHangQuanAo.DAL;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.Controllers
{
    /// <summary>
    /// BÀI 1 & BÀI 3 - LAB 5: Controller Quản lý sản phẩm thời trang (thay thế cho quản lý đồ uống)
    /// Hỗ trợ đầy đủ CRUD, Lọc theo danh mục và Tìm kiếm theo tên
    /// </summary>
    public class ProductsController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public ProductsController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // ==========================================
        // BÀI 1 & 3: XEM DANH SÁCH + TÌM KIẾM + LỌC
        // ==========================================
        [Authorize(Policy = "EmployeeOrManager")]
        public IActionResult Index(int? categoryId, string? keyword)
        {
            ViewData["Title"] = "Quản lý sản phẩm thời trang";

            // BÀI 3: Lọc theo danh mục và tìm kiếm theo tên/mã
            var products = ProductDAL.Search(categoryId, keyword);

            // Nạp danh sách danh mục để đổ vào Dropdown lọc
            var categories = CategoryDAL.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentKeyword = keyword;

            return View(products);
        }

        // ==========================================
        // BÀI 1: CHI TIẾT SẢN PHẨM (Details)
        // ==========================================
        [Authorize(Policy = "EmployeeOrManager")]
        public IActionResult Details(int id)
        {
            var product = ProductDAL.GetById(id);
            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm yêu cầu!";
                return RedirectToAction(nameof(Index));
            }

            var category = CategoryDAL.GetById(product.CategoryId);
            ViewBag.CategoryName = category?.Name ?? "Chưa phân loại";

            ViewData["Title"] = $"Chi tiết: {product.Name}";
            return View(product);
        }

        // ==========================================
        // BÀI 1: THÊM MỚI SẢN PHẨM (Create)
        // ==========================================
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Thêm mới sản phẩm thời trang";
            var categories = CategoryDAL.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(new ProductDAL { Active = true, Code = "SP" + DateTime.Now.ToString("yyyyMMddHHmmss") });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Create(ProductDAL product, IFormFile? imageFile)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên sản phẩm.");
            }
            if (string.IsNullOrWhiteSpace(product.Code))
            {
                ModelState.AddModelError("Code", "Vui lòng nhập mã sản phẩm.");
            }
            if (product.SellingPrice <= 0)
            {
                ModelState.AddModelError("SellingPrice", "Giá bán phải lớn hơn 0.");
            }

            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh qua FileUtil
                if (imageFile != null && imageFile.Length > 0)
                {
                    if (FileUtil.IsValidImage(imageFile, out string error))
                    {
                        string savedUrl = await FileUtil.SaveFileAsync(imageFile, _env.WebRootPath, "uploads");
                        // Lưu tên file để tương thích với template ~/uploads/{d.Image}
                        product.Image = Path.GetFileName(savedUrl);
                    }
                    else
                    {
                        ModelState.AddModelError("Image", error);
                        var categoriesList = CategoryDAL.GetAll();
                        ViewBag.Categories = new SelectList(categoriesList, "Id", "Name", product.CategoryId);
                        return View(product);
                    }
                }

                int newId = ProductDAL.Insert(product);
                if (newId > 0)
                {
                    TempData["Success"] = $"Thêm sản phẩm \"{product.Name}\" thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Thêm sản phẩm thất bại. Vui lòng thử lại.");
            }

            var categories = CategoryDAL.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // ==========================================
        // BÀI 1: CHỈNH SỬA SẢN PHẨM (Edit)
        // ==========================================
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Edit(int id)
        {
            var product = ProductDAL.GetById(id);
            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            var categories = CategoryDAL.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            ViewData["Title"] = $"Chỉnh sửa: {product.Name}";
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Edit(int id, ProductDAL product, IFormFile? imageFile)
        {
            if (id != product.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                ModelState.AddModelError("Name", "Tên sản phẩm không được để trống.");
            }

            if (ModelState.IsValid)
            {
                // Lấy thông tin cũ để giữ ảnh nếu không upload ảnh mới
                var oldProduct = ProductDAL.GetById(id);
                string currentImage = oldProduct?.Image ?? "";

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (FileUtil.IsValidImage(imageFile, out string error))
                    {
                        string savedUrl = await FileUtil.SaveFileAsync(imageFile, _env.WebRootPath, "uploads");
                        product.Image = Path.GetFileName(savedUrl);

                        // Xóa ảnh cũ nếu có
                        if (!string.IsNullOrEmpty(currentImage))
                        {
                            FileUtil.DeleteFile($"/uploads/{currentImage}", _env.WebRootPath);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Image", error);
                        var categoriesList = CategoryDAL.GetAll();
                        ViewBag.Categories = new SelectList(categoriesList, "Id", "Name", product.CategoryId);
                        return View(product);
                    }
                }
                else
                {
                    product.Image = currentImage; // Giữ nguyên ảnh cũ
                }

                bool success = ProductDAL.Update(product);
                if (success)
                {
                    TempData["Success"] = $"Cập nhật sản phẩm \"{product.Name}\" thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cập nhật sản phẩm không thành công.");
            }

            var categories = CategoryDAL.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // ==========================================
        // BÀI 1: XÓA SẢN PHẨM (Delete)
        // ==========================================
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Delete(int id)
        {
            var product = ProductDAL.GetById(id);
            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            var category = CategoryDAL.GetById(product.CategoryId);
            ViewBag.CategoryName = category?.Name ?? "Chưa phân loại";

            ViewData["Title"] = $"Xác nhận xóa: {product.Name}";
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = ProductDAL.GetById(id);
            if (product == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction(nameof(Index));
            }

            // Xóa file ảnh vật lý nếu có
            if (!string.IsNullOrEmpty(product.Image))
            {
                FileUtil.DeleteFile($"/uploads/{product.Image}", _env.WebRootPath);
            }

            bool success = ProductDAL.Delete(id);
            if (success)
            {
                TempData["Success"] = $"Đã xóa sản phẩm \"{product.Name}\" thành công!";
            }
            else
            {
                TempData["Error"] = "Xóa sản phẩm thất bại. Có thể sản phẩm đang có chi tiết đơn hàng liên kết.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
