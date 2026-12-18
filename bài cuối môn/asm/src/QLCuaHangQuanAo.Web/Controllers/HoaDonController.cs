using System;
using System.Linq;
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
            ViewBag.SizeRequests = SizeExchangeStore.GetByOrder(_env.ContentRootPath, id);
            return View(hoaDon);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XuLyDoiSize(string requestId, int maHoaDon, string hanhDong)
        {
            bool isApprove = string.Equals(hanhDong, "Duyet", StringComparison.OrdinalIgnoreCase);
            string newStatus = isApprove ? "Đã xác nhận" : "Đã hủy";
            string nguoiXuLy = User.Identity?.Name ?? "Admin";

            var req = SizeExchangeStore.GetByOrder(_env.ContentRootPath, maHoaDon).FirstOrDefault(x => x.Id == requestId);
            if (req == null)
            {
                TempData["Error"] = "Không tìm thấy yêu cầu đổi Size/Màu!";
                return RedirectToAction(nameof(ChiTiet), new { id = maHoaDon });
            }

            if (isApprove)
            {
                var (ok, msg) = await _banHangDAL.DoiBienTheDonHangAsync(
                    req.MaHoaDon,
                    req.MaChiTiet,
                    req.TenSanPham,
                    req.SizeMoi,
                    req.MauMoi);
                if (!ok)
                {
                    TempData["Error"] = msg;
                    return RedirectToAction(nameof(ChiTiet), new { id = maHoaDon });
                }
            }

            var updated = SizeExchangeStore.UpdateStatus(_env.ContentRootPath, requestId, newStatus, nguoiXuLy);
            if (updated == null)
            {
                TempData["Error"] = "Không thể cập nhật trạng thái yêu cầu!";
                return RedirectToAction(nameof(ChiTiet), new { id = maHoaDon });
            }

            string mauInfoMoi = string.IsNullOrWhiteSpace(updated.MauMoi) ? "" : $" - Màu {updated.MauMoi}";
            string mauInfoCu = string.IsNullOrWhiteSpace(updated.MauCu) ? "" : $" ({updated.MauCu})";

            if (isApprove)
            {
                StaffNotificationHub.PushToCustomer(
                    _env.ContentRootPath,
                    updated.MaKhachHang,
                    updated.SoDienThoai,
                    "CAP_NHAT_DON",
                    $"Đã xác nhận đổi Size/Màu #{updated.SoHoaDon}",
                    $"Quản trị viên đã xác nhận và cập nhật \"{updated.TenSanPham}\" sang Size {updated.SizeMoi}{mauInfoMoi} trên đơn hàng của bạn!",
                    updated.MaHoaDon,
                    updated.SoHoaDon);
                TempData["Success"] = $"Đã xác nhận và đổi đơn #{updated.SoHoaDon} sang Size {updated.SizeMoi}{mauInfoMoi} thành công!";
            }
            else
            {
                StaffNotificationHub.PushToCustomer(
                    _env.ContentRootPath,
                    updated.MaKhachHang,
                    updated.SoDienThoai,
                    "HUY_DON",
                    $"Yêu cầu đổi Size/Màu #{updated.SoHoaDon} đã bị hủy",
                    $"Rất tiếc, yêu cầu đổi \"{updated.TenSanPham}\" từ Size {updated.SizeCu}{mauInfoCu} sang Size {updated.SizeMoi}{mauInfoMoi} chưa thể thực hiện.",
                    updated.MaHoaDon,
                    updated.SoHoaDon);
                TempData["Success"] = $"Đã hủy yêu cầu đổi Size/Màu của đơn #{updated.SoHoaDon} và gửi thông báo tới khách hàng.";
            }

            return RedirectToAction(nameof(ChiTiet), new { id = maHoaDon });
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
