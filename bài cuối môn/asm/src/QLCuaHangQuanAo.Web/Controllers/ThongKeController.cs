using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;

namespace QLCuaHangQuanAo.Web.Controllers
{
    [Authorize(Roles = "Admin,QuanLyKho")]
    public class ThongKeController : Controller
    {
        private readonly ThongKeDAL _thongKeDAL;
        private readonly BanHangDAL _banHangDAL;
        private readonly SanPhamDAL _sanPhamDAL;

        public ThongKeController(ThongKeDAL thongKeDAL, BanHangDAL banHangDAL, SanPhamDAL sanPhamDAL)
        {
            _thongKeDAL = thongKeDAL;
            _banHangDAL = banHangDAL;
            _sanPhamDAL = sanPhamDAL;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var stats = await _thongKeDAL.LayThongKeTongQuanAsync();
            return View(stats);
        }

        public async Task<IActionResult> CanhBaoTonKho(int nguong = 20)
        {
            ViewBag.Nguong = nguong;
            var dsSapHet = await _thongKeDAL.LayDanhSachSapHetHangAsync(nguong);
            return View(dsSapHet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhapKhoNhanh(int maBienThe, int soLuongThem = 20, int nguong = 20)
        {
            var ok = await _sanPhamDAL.NhapKhoNhanhAsync(maBienThe, soLuongThem);
            if (ok)
            {
                TempData["Success"] = $"Đã nhập kho nhanh thêm +{soLuongThem} chiếc thành công!";
            }
            else
            {
                TempData["Error"] = "Nhập kho thất bại, vui lòng thử lại!";
            }
            return RedirectToAction(nameof(CanhBaoTonKho), new { nguong });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> XuatBaoCaoExcel()
        {
            var hoaDons = await _banHangDAL.LayDanhSachHoaDonAsync();
            var sb = new StringBuilder();
            sb.AppendLine("Số Hóa Đơn,Ngày Tạo,Khách Hàng,Số Điện Thoại,Thu Ngân,Tổng Tiền Hàng,Giảm Giá,Tổng Thanh Toán,Phương Thức,Trạng Thái");

            foreach (var hd in hoaDons)
            {
                string khach = (hd.KhachHang?.HoTen ?? "Khách vãng lai").Replace(",", " ");
                string sdt = hd.KhachHang?.SoDienThoai ?? "-";
                string thuNgan = (hd.NguoiDung?.HoTen ?? "Admin").Replace(",", " ");
                sb.AppendLine($"{hd.SoHoaDon},{hd.NgayTao:dd/MM/yyyy HH:mm},{khach},{sdt},{thuNgan},{hd.TongTienHang},{hd.GiamGia},{hd.TongThanhToan},{hd.PhuongThucThanhToan},{hd.TrangThai}");
            }

            byte[] buffer = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(buffer, "text/csv; charset=utf-8", $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
    }
}
