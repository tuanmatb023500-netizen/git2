using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.Controllers
{
    /// <summary>
    /// Controller quản lý danh mục quần áo CRUD cơ bản (Phần II - Bài 2 - LAB 4)
    /// Phân quyền: Xem danh sách và chi tiết (EmployeeOrManager); Thêm/Sửa/Xóa (ManagerOnly)
    /// </summary>
    public class CategoriesController : Controller
    {
        private readonly CategoryDAL _categoryDal;

        public CategoriesController(CategoryDAL categoryDal)
        {
            _categoryDal = categoryDal;
        }

        // GET: /Categories
        [Authorize(Policy = "EmployeeOrManager")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Danh mục Quần Áo";
            var list = CategoryDAL.GetAll();
            return View(list);
        }

        // GET: /Categories/Details/5
        [Authorize(Policy = "EmployeeOrManager")]
        public IActionResult Details(int id)
        {
            var category = CategoryDAL.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            // Lấy danh sách sản phẩm thuộc danh mục này
            var products = ProductDAL.GetByCategoryId(id);
            ViewBag.Products = products;

            ViewData["Title"] = $"Chi tiết danh mục: {category.Name}";
            return View(category);
        }

        // GET: /Categories/Create
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Thêm mới danh mục quần áo";
            var category = new CategoryDAL { Active = true };
            return View(category);
        }

        // POST: /Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Create(CategoryDAL category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên danh mục quần áo.");
            }

            if (ModelState.IsValid)
            {
                int newId = CategoryDAL.Insert(category);
                if (newId > 0)
                {
                    TempData["Success"] = $"Thêm danh mục \"{category.Name}\" thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Thêm danh mục thất bại. Vui lòng thử lại.");
            }

            ViewData["Title"] = "Thêm mới danh mục quần áo";
            return View(category);
        }

        // GET: /Categories/Edit/5
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Edit(int id)
        {
            var category = CategoryDAL.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            ViewData["Title"] = $"Chỉnh sửa danh mục: {category.Name}";
            return View(category);
        }

        // POST: /Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Edit(int id, CategoryDAL category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("Name", "Tên danh mục không được để trống.");
            }

            if (ModelState.IsValid)
            {
                bool success = CategoryDAL.Update(category);
                if (success)
                {
                    TempData["Success"] = $"Cập nhật danh mục \"{category.Name}\" thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cập nhật không thành công. Vui lòng kiểm tra lại.");
            }

            ViewData["Title"] = $"Chỉnh sửa danh mục: {category.Name}";
            return View(category);
        }

        // GET: /Categories/Delete/5
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult Delete(int id)
        {
            var category = CategoryDAL.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            var products = ProductDAL.GetByCategoryId(id);
            ViewBag.ProductCount = products?.Count ?? 0;

            ViewData["Title"] = $"Xác nhận xóa danh mục: {category.Name}";
            return View(category);
        }

        // POST: /Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOnly")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = CategoryDAL.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            // Kiểm tra ràng buộc dữ liệu: không cho xóa nếu đang có sản phẩm
            var products = ProductDAL.GetByCategoryId(id);
            if (products != null && products.Count > 0)
            {
                TempData["Error"] = $"Không thể xóa danh mục \"{category.Name}\" vì đang có {products.Count} sản phẩm liên kết!";
                return RedirectToAction(nameof(Index));
            }

            bool success = CategoryDAL.Delete(id);
            if (success)
            {
                TempData["Success"] = $"Đã xóa danh mục \"{category.Name}\" thành công!";
            }
            else
            {
                TempData["Error"] = "Xóa danh mục thất bại. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
