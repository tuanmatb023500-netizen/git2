using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin,NhanVien,QuanLyKho")]
    public class HoaDonController : Controller
    {
        private readonly BanHangDAL _banHangDAL;
        private readonly IWebHostEnvironment _env;

        public HoaDonController(BanHangDAL banHangDAL, IWebHostEnvironment env)
        {
            _banHangDAL = banHangDAL;
            _env = env;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay, string? tuKhoa, string? trangThai)
        {
            var dsHoaDon = await _banHangDAL.LayDanhSachHoaDonAsync(tuNgay, denNgay, tuKhoa);
            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
            {
                if (trangThai == "Hoàn thành")
                {
                    dsHoaDon = dsHoaDon.FindAll(h => h.TrangThai == "Hoàn thành" || h.TrangThai == "Đã thanh toán");
                }
                else
                {
                    dsHoaDon = dsHoaDon.FindAll(h => h.TrangThai == trangThai);
                }
            }
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThai = trangThai ?? "TatCa";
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

        [Authorize(Roles = "Admin,NhanVien,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string trangThaiMoi)
        {
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(id);
            var (success, message) = await _banHangDAL.CapNhatTrangThaiDonAsync(id, trangThaiMoi);
            if (success)
            {
                if (hd != null && (hd.MaKhachHang.HasValue || !string.IsNullOrWhiteSpace(hd.KhachHang?.SoDienThoai)))
                {
                    StaffNotificationHub.PushToCustomer(
                        _env.ContentRootPath,
                        hd.MaKhachHang,
                        hd.KhachHang?.SoDienThoai,
                        "CAP_NHAT_DON",
                        $"Cập nhật đơn hàng #{hd.SoHoaDon}",
                        $"Đơn hàng #{hd.SoHoaDon} ({hd.TongThanhToan:N0} đ) của bạn đã chuyển sang trạng thái: \"{trangThaiMoi}\".",
                        hd.MaHoaDon,
                        hd.SoHoaDon);
                }
                TempData["Success"] = message;
            }
            else
            {
                TempData["Error"] = message;
            }
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [Authorize(Roles = "Admin,NhanVien,QuanLyKho")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyHoaDon(int id, string? lyDo)
        {
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(id);
            string vaiTroHuy = User.IsInRole("Admin") ? "Quản trị viên"
                             : User.IsInRole("QuanLyKho") ? "Thủ kho"
                             : "Nhân viên";
            string tenNguoiHuy = User.Identity?.Name ?? vaiTroHuy;
            bool coLyDo = !string.IsNullOrWhiteSpace(lyDo);
            string lyDoLuu = coLyDo ? lyDo!.Trim() : $"{vaiTroHuy} ({tenNguoiHuy}) hủy đơn";

            var (success, message) = await _banHangDAL.HuyHoaDonAsync(id, lyDoLuu);
            if (success)
            {
                if (hd != null)
                {
                    string chiTietLyDo = coLyDo ? $" Lý do: \"{lyDo!.Trim()}\"." : "";

                    // 1. Gửi thông báo trực tiếp tới tài khoản Khách hàng của đơn hàng này
                    StaffNotificationHub.PushToCustomer(
                        _env.ContentRootPath,
                        hd.MaKhachHang,
                        hd.KhachHang?.SoDienThoai,
                        "HUY_DON",
                        $"Đơn hàng #{hd.SoHoaDon} đã bị hủy",
                        $"Đơn hàng #{hd.SoHoaDon} ({hd.TongThanhToan:N0} đ) của bạn đã bị hủy bởi {vaiTroHuy}.{chiTietLyDo}",
                        hd.MaHoaDon,
                        hd.SoHoaDon);

                    // 2. Gửi thông báo cho các bộ phận nội bộ khác biết đơn đã hủy & hoàn kho
                    string actorKey = "staff_" + (User.FindFirstValue("Username") ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");
                    StaffNotificationHub.PushToStaff(
                        _env.ContentRootPath,
                        "HUY_DON",
                        $"Đã hủy đơn #{hd.SoHoaDon}",
                        $"{vaiTroHuy} {tenNguoiHuy} đã hủy đơn #{hd.SoHoaDon} ({hd.TongThanhToan:N0} đ).{chiTietLyDo} Tồn kho đã được hoàn lại!",
                        hd.MaHoaDon,
                        hd.SoHoaDon,
                        actorKey);
                }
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
