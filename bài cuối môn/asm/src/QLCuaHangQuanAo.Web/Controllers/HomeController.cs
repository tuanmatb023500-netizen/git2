using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;

namespace QLCuaHangQuanAo.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ThongKeDAL _thongKeDAL;

        public HomeController(ThongKeDAL thongKeDAL)
        {
            _thongKeDAL = thongKeDAL;
        }

        [Authorize(Roles = "Admin,NhanVien,QuanLyKho")]
        public async Task<IActionResult> Index()
        {
            var stats = await _thongKeDAL.LayThongKeTongQuanAsync();
            return View(stats);
        }

        [AllowAnonymous]
        public IActionResult GioiThieu()
        {
            return View("Landing");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult NotFoundPage()
        {
            Response.StatusCode = 404;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
