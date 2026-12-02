using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.DAL;
using QuanLyCuaHangQuanAo.Models;

namespace QuanLyCuaHangQuanAo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Trang chủ - Quản lý Cửa hàng Quần áo";

            // Lấy số liệu thống kê hiển thị trang chủ
            try
            {
                var categories = CategoryDAL.GetAll();
                var products = ProductDAL.GetAll();
                var users = UserDAL.GetAll();

                ViewBag.CategoryCount = categories?.Count ?? 0;
                ViewBag.ProductCount = products?.Count ?? 0;
                ViewBag.UserCount = users?.Count ?? 0;
                ViewBag.RecentCategories = categories?.Take(5).ToList();
            }
            catch
            {
                ViewBag.CategoryCount = 0;
                ViewBag.ProductCount = 0;
                ViewBag.UserCount = 0;
            }

            return View();
        }

        // GET: /Home/AccessDenied
        public IActionResult AccessDenied()
        {
            ViewData["Title"] = "Từ chối truy cập (403)";
            return View();
        }

        // GET: /Home/Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
