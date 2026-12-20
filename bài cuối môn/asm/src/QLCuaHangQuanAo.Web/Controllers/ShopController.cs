using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    public class ProductReviewItem
    {
        public int MaSanPham { get; set; }
        public string TenKhach { get; set; } = string.Empty;
        public int SoSao { get; set; } = 5;
        public string PhanLoai { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public DateTime NgayDanhGia { get; set; } = DateTime.Now;
    }

    public class ShopController : Controller
    {
        private readonly SanPhamDAL _sanPhamDAL;
        private readonly DanhMucDAL _danhMucDAL;
        private readonly BanHangDAL _banHangDAL;
        private readonly NguoiDungDAL _nguoiDungDAL;
        private readonly KhachHangDAL _khachHangDAL;
        private readonly ThongKeDAL _thongKeDAL;
        private readonly IWebHostEnvironment _env;
        private const string SHOP_CART_KEY = "SHOPVIET_ONLINE_CART";

        public ShopController(
            SanPhamDAL sanPhamDAL,
            DanhMucDAL danhMucDAL,
            BanHangDAL banHangDAL,
            NguoiDungDAL nguoiDungDAL,
            KhachHangDAL khachHangDAL,
            ThongKeDAL thongKeDAL,
            IWebHostEnvironment env)
        {
            _sanPhamDAL = sanPhamDAL;
            _danhMucDAL = danhMucDAL;
            _banHangDAL = banHangDAL;
            _nguoiDungDAL = nguoiDungDAL;
            _khachHangDAL = khachHangDAL;
            _thongKeDAL = thongKeDAL;
            _env = env;
        }

        private List<CartItemViewModel> LayGioHangSession()
        {
            var json = HttpContext.Session.GetString(SHOP_CART_KEY);
            if (string.IsNullOrEmpty(json)) return new List<CartItemViewModel>();
            return JsonSerializer.Deserialize<List<CartItemViewModel>>(json) ?? new List<CartItemViewModel>();
        }

        private void LuuGioHangSession(List<CartItemViewModel> cart)
        {
            HttpContext.Session.SetString(SHOP_CART_KEY, JsonSerializer.Serialize(cart));
        }

        private decimal TinhGiamGiaVoucher(string? maVoucher, decimal tongTienHang)
        {
            if (string.IsNullOrWhiteSpace(maVoucher)) return 0;
            return maVoucher.Trim().ToUpperInvariant() switch
            {
                "SHOPVIET20" => tongTienHang >= 200000 ? 20000 : 0,
                "FREESHIP50" => tongTienHang >= 500000 ? 50000 : 0,
                _ => 0
            };
        }

        private async Task<KhachHang?> LayKhachHangHienTaiAsync()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated) return null;
            if (int.TryParse(User.FindFirstValue("MaKhachHang"), out int maKh) && maKh > 0)
            {
                return await _khachHangDAL.LayTheoIdAsync(maKh);
            }
            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid) && uid > 0)
            {
                var u = await _nguoiDungDAL.LayTheoIdAsync(uid);
                if (u?.MaKhachHang != null)
                {
                    return await _khachHangDAL.LayTheoIdAsync(u.MaKhachHang.Value);
                }
            }
            return null;
        }

        private string GetReviewsFilePath()
        {
            string dir = Path.Combine(_env.ContentRootPath, "App_Data");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, "product_reviews.json");
        }

        private List<ProductReviewItem> LoadReviewsForProduct(int maSanPham)
        {
            string path = GetReviewsFilePath();
            List<ProductReviewItem> all = new();
            if (System.IO.File.Exists(path))
            {
                try
                {
                    all = JsonSerializer.Deserialize<List<ProductReviewItem>>(System.IO.File.ReadAllText(path)) ?? new();
                }
                catch { all = new(); }
            }

            var list = all.Where(r => r.MaSanPham == maSanPham).OrderByDescending(r => r.NgayDanhGia).ToList();
            if (!list.Any())
            {
                // Đánh giá mặc định chân thực của khách đã mua
                list = new List<ProductReviewItem>
                {
                    new ProductReviewItem
                    {
                        MaSanPham = maSanPham,
                        TenKhach = "Vũ Thị Mai Anh",
                        SoSao = 5,
                        PhanLoai = "Size M • Chuẩn form",
                        NoiDung = "Chất vải dày dặn, thoáng mát, đường may rất kỹ không có chỉ thừa. Shop đóng gói cẩn thận và giao siêu nhanh!",
                        NgayDanhGia = DateTime.Now.AddDays(-5)
                    },
                    new ProductReviewItem
                    {
                        MaSanPham = maSanPham,
                        TenKhach = "Trần Văn Nam",
                        SoSao = 5,
                        PhanLoai = "Size L • Mặc vừa đẹp",
                        NoiDung = "Màu sắc bên ngoài đẹp y hình, mặc lên tôn dáng lắm. Áp thêm mã giảm giá của shop nên giá quá hời.",
                        NgayDanhGia = DateTime.Now.AddDays(-12)
                    },
                    new ProductReviewItem
                    {
                        MaSanPham = maSanPham,
                        TenKhach = "Phạm Minh Tuấn",
                        SoSao = 4,
                        PhanLoai = "Size XL",
                        NoiDung = "Sản phẩm chính hãng, form chuẩn. Sẽ tiếp tục ủng hộ ShopViet lần sau.",
                        NgayDanhGia = DateTime.Now.AddDays(-18)
                    }
                };
            }
            return list;
        }

        // TRANG CHỦ CỬA HÀNG THỜI TRANG TRỰC TUYẾN
        public async Task<IActionResult> Index(
            string? tuKhoa,
            int? maDanhMuc,
            int? maThuongHieu,
            string? khoangGia,
            string? mauSac,
            string? sapXep,
            int trang = 1)
        {
            var allActive = (await _sanPhamDAL.LayDanhSachSanPhamAsync())
                .Where(s => s.TrangThai)
                .ToList();

            // Tách riêng ảnh đại diện cho từng khu vực (Banner, Danh mục, Thương hiệu, Flash Sale) để KHÔNG trùng lặp ngay trên Trang chủ
            var usedOnHomeSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string PickDistinctImage(IEnumerable<SanPhamViewModel> candidates)
            {
                var found = candidates.FirstOrDefault(x => !string.IsNullOrEmpty(x.HinhAnh) && !usedOnHomeSections.Contains(x.HinhAnh!));
                if (found != null && !string.IsNullOrEmpty(found.HinhAnh))
                {
                    usedOnHomeSections.Add(found.HinhAnh);
                    return found.HinhAnh;
                }
                return candidates.FirstOrDefault()?.HinhAnh ?? "";
            }

            var bannerShowcase = new List<SanPhamViewModel>();
            foreach (var sp in allActive)
            {
                if (!string.IsNullOrEmpty(sp.HinhAnh) && !usedOnHomeSections.Contains(sp.HinhAnh))
                {
                    usedOnHomeSections.Add(sp.HinhAnh);
                    bannerShowcase.Add(sp);
                    if (bannerShowcase.Count >= 8) break;
                }
            }

            var catImages = allActive
                .GroupBy(s => s.MaDanhMuc)
                .ToDictionary(g => g.Key, g => PickDistinctImage(g));

            var brandImages = allActive
                .GroupBy(s => s.MaThuongHieu)
                .ToDictionary(g => g.Key, g => PickDistinctImage(g));

            var flashSaleItems = new List<SanPhamViewModel>();
            foreach (var sp in allActive)
            {
                if (!string.IsNullOrEmpty(sp.HinhAnh) && !usedOnHomeSections.Contains(sp.HinhAnh))
                {
                    usedOnHomeSections.Add(sp.HinhAnh);
                    flashSaleItems.Add(sp);
                    if (flashSaleItems.Count >= 6) break;
                }
            }

            var dsSanPham = (await _sanPhamDAL.LayDanhSachSanPhamAsync(tuKhoa, maDanhMuc, maThuongHieu, mauSac))
                .Where(s => s.TrangThai)
                .ToList();

            var danhSachMauSac = allActive
                .SelectMany(s => s.BienThes)
                .Where(b => !string.IsNullOrWhiteSpace(b.MauSac) && b.SoLuongTon > 0)
                .Select(b => b.MauSac.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m)
                .ToList();

            if (!string.IsNullOrEmpty(khoangGia))
            {
                dsSanPham = khoangGia switch
                {
                    "duoi-300" => dsSanPham.Where(s => s.GiaBan < 300000).ToList(),
                    "300-500" => dsSanPham.Where(s => s.GiaBan >= 300000 && s.GiaBan <= 500000).ToList(),
                    "tren-500" => dsSanPham.Where(s => s.GiaBan > 500000).ToList(),
                    _ => dsSanPham
                };
            }

            dsSanPham = sapXep switch
            {
                "gia-tang" => dsSanPham.OrderBy(s => s.GiaBan).ToList(),
                "gia-giam" => dsSanPham.OrderByDescending(s => s.GiaBan).ToList(),
                "moi-nhat" => dsSanPham.OrderByDescending(s => s.MaSanPham).ToList(),
                _ => dsSanPham.OrderByDescending(s => s.TongSoLuongTon).ToList()
            };

            const int pageSize = 18; // 3 hàng x 6 cột gọn gàng, chuyên nghiệp
            int totalItems = dsSanPham.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (trang < 1) trang = 1;
            if (trang > totalPages) trang = totalPages;
            var pagedSanPham = dsSanPham.Skip((trang - 1) * pageSize).Take(pageSize).ToList();

            var stats = await _thongKeDAL.LayThongKeTongQuanAsync();

            ViewBag.DanhMucs = await _danhMucDAL.LayTatCaDanhMucAsync();
            ViewBag.ThuongHieus = await _danhMucDAL.LayTatCaThuongHieuAsync();
            ViewBag.CatImages = catImages;
            ViewBag.BrandImages = brandImages;
            ViewBag.BannerShowcase = bannerShowcase;
            ViewBag.FlashSale = flashSaleItems;
            ViewBag.TopSelling = stats.TopSellingProducts;
            ViewBag.AllActive = allActive;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.MaThuongHieu = maThuongHieu;
            ViewBag.KhoangGia = khoangGia;
            ViewBag.MauSac = mauSac;
            ViewBag.DanhSachMauSac = danhSachMauSac;
            ViewBag.SapXep = sapXep;
            ViewBag.TrangHienTai = trang;
            ViewBag.TongTrang = totalPages;
            ViewBag.TongSanPham = totalItems;
            ViewBag.PageSize = pageSize;

            return View(pagedSanPham);
        }

        // CHI TIẾT SẢN PHẨM (CHỌN SIZE / MÀU + SIZE GUIDE + BRAND MALL + ĐÁNH GIÁ 5 SAO)
        public async Task<IActionResult> ChiTiet(int id, int? locSao = null)
        {
            var sp = await _sanPhamDAL.LayTheoIdAsync(id);
            if (sp == null || !sp.TrangThai)
            {
                return View("KhongTonTai");
            }

            var allSameCat = (await _sanPhamDAL.LayDanhSachSanPhamAsync(null, sp.MaDanhMuc, null))
                .Where(s => s.TrangThai && s.MaSanPham != sp.MaSanPham)
                .Take(5)
                .ToList();

            var reviews = LoadReviewsForProduct(id);
            double avgStar = reviews.Any() ? Math.Round(reviews.Average(r => r.SoSao), 1) : 5.0;
            var filteredReviews = locSao.HasValue && locSao.Value >= 1 && locSao.Value <= 5
                ? reviews.Where(r => r.SoSao == locSao.Value).ToList()
                : reviews;

            ViewBag.SanPhamLienQuan = allSameCat;
            ViewBag.Reviews = filteredReviews;
            ViewBag.TotalReviews = reviews.Count;
            ViewBag.AvgStar = avgStar;
            ViewBag.LocSao = locSao;
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuiDanhGia(int maSanPham, int soSao, string? phanLoai, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["Error"] = "Vui lòng nhập nội dung nhận xét sản phẩm!";
                return RedirectToAction(nameof(ChiTiet), new { id = maSanPham });
            }

            if (soSao < 1) soSao = 1;
            if (soSao > 5) soSao = 5;

            string path = GetReviewsFilePath();
            List<ProductReviewItem> all = new();
            if (System.IO.File.Exists(path))
            {
                try { all = JsonSerializer.Deserialize<List<ProductReviewItem>>(System.IO.File.ReadAllText(path)) ?? new(); }
                catch { all = new(); }
            }

            // Nếu sản phẩm chưa có trong file thì lưu cả 3 đánh giá gốc vào trước
            if (!all.Any(r => r.MaSanPham == maSanPham))
            {
                all.AddRange(LoadReviewsForProduct(maSanPham));
            }

            string tenKhach = (User.Identity != null && User.Identity.IsAuthenticated && !string.IsNullOrWhiteSpace(User.Identity.Name))
                ? User.Identity.Name!
                : "Khách mua hàng";

            all.Add(new ProductReviewItem
            {
                MaSanPham = maSanPham,
                TenKhach = tenKhach,
                SoSao = soSao,
                PhanLoai = string.IsNullOrWhiteSpace(phanLoai) ? "Mua tại ShopViet" : phanLoai.Trim(),
                NoiDung = noiDung.Trim(),
                NgayDanhGia = DateTime.Now
            });

            System.IO.File.WriteAllText(path, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
            TempData["Success"] = "Cảm ơn bạn đã gửi đánh giá sản phẩm!";
            return RedirectToAction(nameof(ChiTiet), new { id = maSanPham });
        }

        // DANH SÁCH SẢN PHẨM YÊU THÍCH (WISHLIST)
        public async Task<IActionResult> YeuThich(string? ids)
        {
            var idList = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                foreach (var part in ids.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part.Trim(), out int pid)) idList.Add(pid);
                }
            }

            var allProducts = await _sanPhamDAL.LayDanhSachSanPhamAsync();
            var favs = allProducts.Where(p => p.TrangThai && idList.Contains(p.MaSanPham)).ToList();
            return View(favs);
        }

        // HỒ SƠ TÀI KHOẢN & HẠNG VIP CỦA KHÁCH HÀNG
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            int userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid) ? uid : 0;
            var user = await _nguoiDungDAL.LayTheoIdAsync(userId);
            if (user == null) return RedirectToAction("Login", "Auth");

            KhachHang? kh = null;
            if (user.MaKhachHang.HasValue)
            {
                kh = await _khachHangDAL.LayTheoIdAsync(user.MaKhachHang.Value);
            }
            var dsDon = await _banHangDAL.LayDonHangCuaKhachAsync(user.MaKhachHang, kh?.SoDienThoai ?? user.SoDienThoai, "TatCa");
            ViewBag.KhachHang = kh;
            ViewBag.DonChoXacNhan = dsDon.Count(d => d.TrangThai == "Chờ xác nhận");
            ViewBag.DonDangGiao = dsDon.Count(d => d.TrangThai == "Đang giao");
            ViewBag.DonHoanThanh = dsDon.Count(d => d.TrangThai == "Hoàn thành" || d.TrangThai == "Đã thanh toán");
            return View(user);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHoSo(string hoTen, string? email, string? soDienThoai, string? diaChi)
        {
            int userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid) ? uid : 0;
            var user = await _nguoiDungDAL.LayTheoIdAsync(userId);
            if (user == null) return RedirectToAction("Login", "Auth");

            user.HoTen = hoTen.Trim();
            user.Email = email?.Trim();
            user.SoDienThoai = soDienThoai?.Trim();
            await _nguoiDungDAL.CapNhatAsync(user);

            if (user.MaKhachHang.HasValue)
            {
                var kh = await _khachHangDAL.LayTheoIdAsync(user.MaKhachHang.Value);
                if (kh != null)
                {
                    kh.HoTen = hoTen.Trim();
                    kh.Email = email?.Trim();
                    if (!string.IsNullOrWhiteSpace(soDienThoai)) kh.SoDienThoai = soDienThoai.Trim();
                    kh.DiaChi = diaChi?.Trim();
                    await _khachHangDAL.CapNhatAsync(kh);
                }
            }

            TempData["Success"] = "Đã cập nhật hồ sơ tài khoản & địa chỉ nhận hàng thành công!";
            return RedirectToAction(nameof(HoSo));
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult LaySoLuongGio()
        {
            var cart = LayGioHangSession();
            return Json(new { count = cart.Sum(c => c.SoLuong) });
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult LayMiniCart()
        {
            var cart = LayGioHangSession();
            return Json(new
            {
                count = cart.Sum(c => c.SoLuong),
                total = cart.Sum(c => c.ThanhTien),
                items = cart.Take(5).Select(c => new
                {
                    tenSanPham = c.TenSanPham,
                    hinhAnh = c.HinhAnh,
                    kichThuoc = c.KichThuoc,
                    soLuong = c.SoLuong,
                    donGia = c.DonGia
                })
            });
        }

        [HttpPost]
        public async Task<IActionResult> ThemVaoGio(int maBienThe, int soLuong = 1)
        {
            if (soLuong <= 0) soLuong = 1;
            var bienThe = await _sanPhamDAL.LayBienTheTheoIdAsync(maBienThe);
            if (bienThe == null || bienThe.SanPham == null || !bienThe.SanPham.TrangThai)
            {
                return Json(new { success = false, message = "Sản phẩm hoặc phân loại không còn khả dụng!" });
            }

            if (bienThe.SoLuongTon <= 0)
            {
                return Json(new { success = false, message = "Phân loại này đã tạm hết hàng!" });
            }

            var cart = LayGioHangSession();
            var existing = cart.FirstOrDefault(c => c.MaBienThe == maBienThe);
            if (existing != null)
            {
                if (existing.SoLuong + soLuong > bienThe.SoLuongTon)
                {
                    return Json(new { success = false, message = $"Kho chỉ còn {bienThe.SoLuongTon} sản phẩm cho phân loại này!" });
                }
                existing.SoLuong += soLuong;
                existing.SoLuongTon = bienThe.SoLuongTon;
            }
            else
            {
                if (soLuong > bienThe.SoLuongTon)
                {
                    return Json(new { success = false, message = $"Kho chỉ còn {bienThe.SoLuongTon} sản phẩm cho phân loại này!" });
                }
                cart.Add(new CartItemViewModel
                {
                    MaBienThe = bienThe.MaBienThe,
                    MaSanPham = bienThe.MaSanPham,
                    MaSPCode = bienThe.SanPham.MaSPCode,
                    TenSanPham = bienThe.SanPham.TenSanPham,
                    HinhAnh = bienThe.SanPham.HinhAnh,
                    KichThuoc = bienThe.KichThuoc,
                    MauSac = bienThe.MauSac,
                    DonGia = bienThe.SanPham.GiaBan,
                    SoLuong = soLuong,
                    SoLuongTon = bienThe.SoLuongTon
                });
            }

            LuuGioHangSession(cart);
            return Json(new
            {
                success = true,
                message = $"Đã thêm {bienThe.SanPham.TenSanPham} (Size {bienThe.KichThuoc} - {bienThe.MauSac}) vào giỏ hàng!",
                count = cart.Sum(c => c.SoLuong)
            });
        }

        private async Task<List<CartItemViewModel>> DongBoGioHangHopLeAsync()
        {
            var cart = LayGioHangSession();
            if (!cart.Any()) return cart;

            var valid = new List<CartItemViewModel>();
            var removedNames = new List<string>();
            bool changed = false;

            foreach (var item in cart)
            {
                var bt = await _sanPhamDAL.LayBienTheTheoIdAsync(item.MaBienThe);
                if (bt == null || bt.SanPham == null || !bt.SanPham.TrangThai || bt.SoLuongTon <= 0)
                {
                    removedNames.Add(item.TenSanPham);
                    changed = true;
                    continue;
                }
                if (item.SoLuong > bt.SoLuongTon)
                {
                    item.SoLuong = bt.SoLuongTon;
                    changed = true;
                }
                item.SoLuongTon = bt.SoLuongTon;
                item.DonGia = bt.SanPham.GiaBan;
                valid.Add(item);
            }

            if (changed)
            {
                if (valid.Any()) LuuGioHangSession(valid);
                else HttpContext.Session.Remove(SHOP_CART_KEY);
                if (removedNames.Any())
                {
                    TempData["Error"] = $"Một số sản phẩm đã ngừng kinh doanh hoặc hết hàng ({string.Join(", ", removedNames.Distinct())}) và đã được gỡ khỏi giỏ hàng.";
                }
            }
            return valid;
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GioHang()
        {
            var cart = await DongBoGioHangHopLeAsync();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatGio(int maBienThe, int soLuong)
        {
            var cart = LayGioHangSession();
            var item = cart.FirstOrDefault(c => c.MaBienThe == maBienThe);
            if (item != null)
            {
                if (soLuong <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    var bienThe = await _sanPhamDAL.LayBienTheTheoIdAsync(maBienThe);
                    int maxStock = bienThe?.SoLuongTon ?? item.SoLuongTon;
                    if (soLuong > maxStock)
                    {
                        TempData["Error"] = $"Phân loại Size {item.KichThuoc} - {item.MauSac} chỉ còn tối đa {maxStock} cái!";
                        item.SoLuong = maxStock;
                    }
                    else
                    {
                        item.SoLuong = soLuong;
                    }
                }
                LuuGioHangSession(cart);
            }
            return RedirectToAction(nameof(GioHang));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaKhoiGio(int maBienThe)
        {
            var cart = LayGioHangSession();
            cart.RemoveAll(c => c.MaBienThe == maBienThe);
            if (cart.Any()) LuuGioHangSession(cart);
            else HttpContext.Session.Remove(SHOP_CART_KEY);
            return RedirectToAction(nameof(GioHang));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaTatCaGio()
        {
            HttpContext.Session.Remove(SHOP_CART_KEY);
            HttpContext.Session.Remove("SHOPVIET_SELECTED_IDS");
            return RedirectToAction(nameof(GioHang));
        }

        // TRANG THANH TOÁN (HỖ TRỢ CHỌN SẢN PHẨM TICK CHECKBOX TỪ GIỎ HÀNG NHƯ SHOPEE)
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ThanhToan(string? voucher, string? selectedIds)
        {
            var fullCart = await DongBoGioHangHopLeAsync();
            var selectedSet = new HashSet<int>();
            if (!string.IsNullOrWhiteSpace(selectedIds))
            {
                foreach (var p in selectedIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(p.Trim(), out int vid)) selectedSet.Add(vid);
                }
            }

            var cart = selectedSet.Any()
                ? fullCart.Where(c => selectedSet.Contains(c.MaBienThe)).ToList()
                : fullCart;

            if (!cart.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất 1 sản phẩm để thanh toán!";
                return RedirectToAction(nameof(GioHang));
            }

            HttpContext.Session.SetString("SHOPVIET_SELECTED_IDS", string.Join(",", cart.Select(c => c.MaBienThe)));

            var model = new OnlineCheckoutViewModel { MaVoucher = voucher };
            var kh = await LayKhachHangHienTaiAsync();

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                model.HoTenNguoiNhan = User.Identity.Name ?? "";
                if (kh != null)
                {
                    model.HoTenNguoiNhan = kh.HoTen;
                    model.SoDienThoai = (kh.SoDienThoai != null && kh.SoDienThoai.StartsWith("GG")) ? "" : (kh.SoDienThoai ?? "");
                    model.DiaChiGiaoHang = kh.DiaChi ?? "";
                }
            }

            decimal tongTienHang = cart.Sum(c => c.ThanhTien);
            decimal giamGia = TinhGiamGiaVoucher(voucher, tongTienHang);

            ViewBag.Cart = cart;
            ViewBag.TongTienHang = tongTienHang;
            ViewBag.GiamGia = giamGia;
            ViewBag.TongThanhToan = Math.Max(0, tongTienHang - giamGia);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToan(OnlineCheckoutViewModel model)
        {
            var fullCart = LayGioHangSession();
            var selStr = HttpContext.Session.GetString("SHOPVIET_SELECTED_IDS");
            var selectedSet = new HashSet<int>();
            if (!string.IsNullOrWhiteSpace(selStr))
            {
                foreach (var p in selStr.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(p.Trim(), out int vid)) selectedSet.Add(vid);
                }
            }

            var cart = selectedSet.Any()
                ? fullCart.Where(c => selectedSet.Contains(c.MaBienThe)).ToList()
                : fullCart;

            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction(nameof(Index));
            }

            var kh = await LayKhachHangHienTaiAsync();
            decimal tongTienHang = cart.Sum(c => c.ThanhTien);
            decimal giamGia = TinhGiamGiaVoucher(model.MaVoucher, tongTienHang);

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                ViewBag.TongTienHang = tongTienHang;
                ViewBag.GiamGia = giamGia;
                ViewBag.TongThanhToan = Math.Max(0, tongTienHang - giamGia);
                return View(model);
            }

            int maNguoiDung;
            int? maKhachHang = null;
            if (User.Identity != null && User.Identity.IsAuthenticated &&
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int currentUserId))
            {
                maNguoiDung = currentUserId;
                maKhachHang = kh?.MaKhachHang;
            }
            else
            {
                maNguoiDung = await _nguoiDungDAL.LayAdminMacDinhIdAsync();
            }

            var (success, message, invoice) = await _banHangDAL.TaoDonHangOnlineAsync(
                maNguoiDung,
                model.HoTenNguoiNhan,
                model.SoDienThoai,
                model.DiaChiGiaoHang,
                giamGia,
                model.PhuongThucThanhToan,
                model.GhiChu,
                cart,
                maKhachHang);

            if (!success || invoice == null)
            {
                TempData["Error"] = message;
                ViewBag.Cart = cart;
                ViewBag.TongTienHang = tongTienHang;
                ViewBag.GiamGia = giamGia;
                ViewBag.TongThanhToan = Math.Max(0, tongTienHang - giamGia);
                return View(model);
            }

            HttpContext.Session.SetString("LAST_ORDER_PHONE", model.SoDienThoai.Trim());

            // Gửi thông báo tức thì cho Admin, Nhân viên & Thủ kho biết có đơn hàng mới
            StaffNotificationHub.Push(
                _env.ContentRootPath,
                "DON_MOI",
                $"Đơn hàng mới #{invoice.SoHoaDon}",
                $"Khách {model.HoTenNguoiNhan} ({model.SoDienThoai}) vừa đặt {cart.Sum(c => c.SoLuong)} sản phẩm ({invoice.TongThanhToan:N0} đ). Kho đã tạm giữ hàng, chờ duyệt & xuất kho!",
                invoice.MaHoaDon,
                invoice.SoHoaDon);

            // Xóa sạch những món đã đặt mua khỏi giỏ hàng và commit Session ngay lập tức
            var paidIds = cart.Select(paid => paid.MaBienThe).ToHashSet();
            var remainingCart = fullCart.Where(c => !paidIds.Contains(c.MaBienThe)).ToList();
            if (remainingCart.Any())
            {
                LuuGioHangSession(remainingCart);
            }
            else
            {
                HttpContext.Session.Remove(SHOP_CART_KEY);
            }
            HttpContext.Session.Remove("SHOPVIET_SELECTED_IDS");
            await HttpContext.Session.CommitAsync();

            return RedirectToAction(nameof(DatHangThanhCong), new { id = invoice.MaHoaDon });
        }

        public async Task<IActionResult> DatHangThanhCong(int id)
        {
            var hoaDon = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hoaDon == null) return RedirectToAction(nameof(Index));
            return View(hoaDon);
        }

        public async Task<IActionResult> DonMua(string? trangThai = "TatCa", string? sdt = null)
        {
            int? maKhachHang = null;
            if (User.Identity != null && User.Identity.IsAuthenticated &&
                int.TryParse(User.FindFirstValue("MaKhachHang"), out int khId) && khId > 0)
            {
                maKhachHang = khId;
            }

            if (string.IsNullOrWhiteSpace(sdt) && !maKhachHang.HasValue)
            {
                sdt = HttpContext.Session.GetString("LAST_ORDER_PHONE");
            }
            else if (!string.IsNullOrWhiteSpace(sdt))
            {
                HttpContext.Session.SetString("LAST_ORDER_PHONE", sdt.Trim());
            }

            var dsDon = await _banHangDAL.LayDonHangCuaKhachAsync(maKhachHang, sdt, trangThai);
            ViewBag.TrangThai = trangThai ?? "TatCa";
            ViewBag.Sdt = sdt;
            ViewBag.DaDangNhapKhach = maKhachHang.HasValue;
            ViewBag.SizeRequests = SizeExchangeStore.LoadAll(_env.ContentRootPath);
            return View(dsDon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeuCauDoiSize(int maHoaDon, int maChiTiet, string tenSanPham, string sizeCu, string sizeMoi, string mauCu, string mauMoi, string? lyDo)
        {
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(maHoaDon);
            if (hd == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng cần đổi Size/Màu!";
                return RedirectToAction(nameof(DonMua));
            }

            if (hd.TrangThai != "Hoàn thành" && hd.TrangThai != "Đã thanh toán")
            {
                TempData["Error"] = "Chỉ hỗ trợ yêu cầu Đổi Size / Màu cho đơn hàng đã hoàn thành!";
                return RedirectToAction(nameof(DonMua));
            }

            var targetCt = (maChiTiet > 0 ? hd.ChiTietHoaDons.FirstOrDefault(c => c.MaChiTiet == maChiTiet) : null)
                ?? hd.ChiTietHoaDons.FirstOrDefault();
            if (targetCt?.BienTheSanPham?.SanPham == null || !targetCt.BienTheSanPham.SanPham.TrangThai)
            {
                TempData["Error"] = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh!";
                return RedirectToAction(nameof(DonMua));
            }

            string tenKhach = hd.KhachHang?.HoTen ?? User.Identity?.Name ?? "Khách hàng";
            var req = new SizeExchangeRequest
            {
                MaHoaDon = hd.MaHoaDon,
                MaChiTiet = maChiTiet,
                SoHoaDon = hd.SoHoaDon,
                MaKhachHang = hd.MaKhachHang,
                TenKhachHang = tenKhach,
                SoDienThoai = hd.KhachHang?.SoDienThoai,
                TenSanPham = string.IsNullOrWhiteSpace(tenSanPham) ? "Sản phẩm trong đơn" : tenSanPham.Trim(),
                SizeCu = (sizeCu ?? "").Trim(),
                SizeMoi = (sizeMoi ?? "").Trim(),
                MauCu = (mauCu ?? "").Trim(),
                MauMoi = string.IsNullOrWhiteSpace(mauMoi) ? (mauCu ?? "").Trim() : mauMoi.Trim(),
                LyDo = string.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim(),
                TrangThai = "Chờ xác nhận",
                NgayGui = DateTime.Now
            };

            SizeExchangeStore.Add(_env.ContentRootPath, req);

            string phanLyDo = string.IsNullOrWhiteSpace(req.LyDo) ? "" : $" — Lý do: \"{req.LyDo}\".";
            StaffNotificationHub.PushToStaff(
                _env.ContentRootPath,
                "DOI_SIZE",
                $"Yêu cầu đổi Size/Màu #{hd.SoHoaDon}",
                $"Khách {tenKhach} muốn đổi \"{req.TenSanPham}\" từ Size {req.SizeCu} ({req.MauCu}) sang Size {req.SizeMoi} ({req.MauMoi}).{phanLyDo} Bấm để Xác nhận hoặc Hủy!",
                hd.MaHoaDon,
                hd.SoHoaDon);

            TempData["Success"] = $"Đã gửi yêu cầu đổi sang Size {req.SizeMoi} - Màu {req.MauMoi} cho đơn #{hd.SoHoaDon}!";
            return RedirectToAction(nameof(DonMua));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDonMua(int id, string? lyDo)
        {
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hd == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction(nameof(DonMua));
            }

            if (hd.TrangThai != "Chờ xác nhận")
            {
                TempData["Error"] = "Chỉ có thể hủy đơn hàng đang ở trạng thái Chờ xác nhận!";
                return RedirectToAction(nameof(DonMua));
            }

            bool coLyDo = !string.IsNullOrWhiteSpace(lyDo);
            string lyDoLuu = coLyDo ? lyDo!.Trim() : "Khách hàng tự hủy đơn";
            var (success, message) = await _banHangDAL.HuyHoaDonAsync(id, lyDoLuu);
            if (success)
            {
                string phanLyDo = coLyDo ? $" — Lý do: \"{lyDo!.Trim()}\"." : ".";
                StaffNotificationHub.PushToStaff(
                    _env.ContentRootPath,
                    "HUY_DON",
                    $"Khách hủy đơn #{hd.SoHoaDon}",
                    $"Khách {hd.KhachHang?.HoTen ?? "mua Online"} vừa hủy đơn #{hd.SoHoaDon} ({hd.TongThanhToan:N0} đ){phanLyDo} Tồn kho đã được hoàn lại!",
                    hd.MaHoaDon,
                    hd.SoHoaDon);
                TempData["Success"] = message;
            }
            else TempData["Error"] = message;

            return RedirectToAction(nameof(DonMua));
        }

        // TRỢ LÝ CHAT THÔNG MINH: TƯ VẤN MUA ĐỒ TỪ CSDL + TÍNH SIZE + LỌC TỪ NGỮ KHÔNG HỢP LỆ
        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
        }

        [HttpPost]
        public async Task<IActionResult> TroLyChat([FromForm] string message)
        {
            string raw = (message ?? "").Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Json(new { blocked = false, reply = "Bạn hãy nhập điều muốn hỏi, mình luôn sẵn sàng hỗ trợ nhé!" });
            }

            // 1. BỘ LỌC TỪ NGỮ KHÔNG HỢP LỆ / TỤC TĨU (KIỂM TRA CẢ CÓ DẤU & KHÔNG DẤU THEO RANH GIỚI TỪ)
            string lowerRaw = raw.ToLowerInvariant();
            string noAccent = RemoveDiacritics(lowerRaw);

            string[] badPhrases =
            {
                "oc cho", "me may", "bo may", "con cho", "do cho", "suc vat", "khon nan",
                "mat day", "chet di", "thang ngu", "con ngu", "dit me", "du ma", "du me",
                "cai lon", "con cac", "cai buoi", "vkl", "vcl", "dcm", "dmm", "dm", "vl",
                "fuck", "shit", "bitch", "asshole", "wtf", "stfu", "idiot", "stupid"
            };
            string[] badSingleWords =
            {
                "ngu", "cac", "lon", "buoi", "dit", "deo", "djt", "cc", "cl", "cho"
            };

            bool hasBadWord = false;
            string masked = raw;

            foreach (var phrase in badPhrases)
            {
                if (Regex.IsMatch(noAccent, $@"(^|[\s,.!?""'()-]){Regex.Escape(phrase)}($|[\s,.!?""'()-])", RegexOptions.IgnoreCase))
                {
                    hasBadWord = true;
                    break;
                }
            }

            if (!hasBadWord)
            {
                var tokens = Regex.Split(noAccent, @"[^\p{L}\p{N}]+").Where(t => t.Length > 0);
                foreach (var t in tokens)
                {
                    if (badSingleWords.Contains(t))
                    {
                        // Tránh chặn nhầm chữ "chợ", "chờ", "chở", "chỗ", "ngủ", "ngũ", "lớn", "lộn" khi người dùng gõ có dấu chuẩn
                        bool isSafeVietnameseWord =
                            (t == "cho" && !Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(chó|cho)($|[^\p{L}])")) ||
                            (t == "ngu" && Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(ngủ|ngũ|ngụ)($|[^\p{L}])")) ||
                            (t == "lon" && Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(lớn|lộn|lơn)($|[^\p{L}])")) ||
                            (t == "deo" && Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(đeo|dẻo|đèo)($|[^\p{L}])")) ||
                            (t == "cac" && Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(các)($|[^\p{L}])"));
                        if (!isSafeVietnameseWord)
                        {
                            hasBadWord = true;
                            break;
                        }
                    }
                }
            }

            if (hasBadWord)
            {
                masked = "*** (Tin nhắn đã bị ẩn do chứa từ ngữ không phù hợp)";
                return Json(new
                {
                    blocked = true,
                    maskedInput = masked,
                    reply = "Tin nhắn của bạn có chứa từ ngữ chưa phù hợp. Vui lòng sử dụng ngôn từ lịch sự để Trợ lý ShopViet hỗ trợ bạn tìm đồ và tư vấn tốt nhất nhé!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Gợi ý đồ bán chạy", "Tìm áo sơ mi nam", "Tư vấn chọn Size" }
                });
            }

            string customerName = (User.Identity != null && User.Identity.IsAuthenticated && !string.IsNullOrWhiteSpace(User.Identity.Name))
                ? User.Identity.Name!
                : "bạn";

            // 2. TƯ VẤN SIZE TỰ ĐỘNG KHI KHÁCH NHẬP CÂN NẶNG / CHIỀU CAO (VD: "65kg mặc size gì", "1m70 60kg")
            var kgMatch = Regex.Match(noAccent, @"(\d{2,3})\s*(kg|ky|ki|can)");
            if (kgMatch.Success && int.TryParse(kgMatch.Groups[1].Value, out int kg) && kg >= 35 && kg <= 120)
            {
                string topSize = kg < 53 ? "S" : kg <= 62 ? "M" : kg <= 72 ? "L" : "XL";
                string pantSize = kg < 55 ? "29" : kg <= 63 ? "30" : kg <= 72 ? "31" : "32";
                return Json(new
                {
                    blocked = false,
                    reply = $"Với cân nặng khoảng {kg}kg, {customerName} nên chọn Áo/Váy Size {topSize} và Quần Size {pantSize} để mặc vừa vặn nhất nhé! Nếu thích mặc rộng rãi (Oversize) bạn có thể nhích lên 1 size, ShopViet hỗ trợ đổi Size miễn phí trong 7 ngày.",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Tìm áo sơ mi đẹp", "Tìm quần jean nam", "Xem mã giảm giá" }
                });
            }

            // 3. Ý ĐỊNH TÌM / MUA SẢN PHẨM THẬT TỪ CSDL (140 SẢN PHẨM)
            bool wantsProduct =
                noAccent.Contains("mua") || noAccent.Contains("tim") || noAccent.Contains("goi y") ||
                noAccent.Contains("tu van do") || noAccent.Contains("ban chay") || noAccent.Contains("mau dep") ||
                noAccent.Contains("so mi") || noAccent.Contains("somi") || noAccent.Contains("ao thun") ||
                noAccent.Contains("polo") || noAccent.Contains("jean") || noAccent.Contains("quan tay") ||
                noAccent.Contains("quan au") || noAccent.Contains("kaki") || noAccent.Contains("vay") ||
                noAccent.Contains("dam") || noAccent.Contains("ao khoac") || noAccent.Contains("blazer") ||
                noAccent.Contains("hoodie") || noAccent.Contains("ao len") || noAccent.Contains("cardigan") ||
                noAccent.Contains("di lam") || noAccent.Contains("cong so") || noAccent.Contains("di tiec") ||
                noAccent.Contains("di choi") || noAccent.Contains("mua dong") || noAccent.Contains("ao ") ||
                noAccent.Contains("quan ") || noAccent.EndsWith(" ao") || noAccent.EndsWith(" quan") ||
                noAccent.Contains("do nam") || noAccent.Contains("do nu") || noAccent.Contains("duoi ");

            if (wantsProduct && !noAccent.Contains("huy don") && !noAccent.Contains("don mua") && !noAccent.Contains("lich su"))
            {
                var allProducts = (await _sanPhamDAL.LayDanhSachSanPhamAsync()).Where(s => s.TrangThai).ToList();
                var query = allProducts.AsEnumerable();

                // Lọc theo danh mục/ngữ cảnh
                int? catFilter = null;
                string catLabel = "thời trang nổi bật";
                if (noAccent.Contains("so mi") || noAccent.Contains("somi") || noAccent.Contains("cong so") || noAccent.Contains("di lam"))
                { catFilter = 1; catLabel = "Áo sơ mi công sở"; }
                else if (noAccent.Contains("thun") || noAccent.Contains("polo") || noAccent.Contains("phong") || noAccent.Contains("di choi"))
                { catFilter = 2; catLabel = "Áo thun & Polo"; }
                else if (noAccent.Contains("jean") || noAccent.Contains("denim"))
                { catFilter = 3; catLabel = "Quần Jean / Denim"; }
                else if (noAccent.Contains("quan tay") || noAccent.Contains("quan au") || noAccent.Contains("kaki"))
                { catFilter = 4; catLabel = "Quần Tây & Kaki"; }
                else if (noAccent.Contains("vay") || noAccent.Contains("dam") || noAccent.Contains("di tiec"))
                { catFilter = 5; catLabel = "Váy & Đầm Nữ"; }
                else if (noAccent.Contains("khoac") || noAccent.Contains("blazer") || noAccent.Contains("bomber") || noAccent.Contains("hoodie"))
                { catFilter = 6; catLabel = "Áo Khoác & Blazer"; }
                else if (noAccent.Contains("len") || noAccent.Contains("cardigan") || noAccent.Contains("mua dong") || noAccent.Contains("lanh"))
                { catFilter = 7; catLabel = "Áo Len & Cardigan"; }

                if (catFilter.HasValue)
                {
                    query = query.Where(s => s.MaDanhMuc == catFilter.Value);
                }

                // Lọc theo giới tính nếu có
                if (noAccent.Contains(" nu") || noAccent.EndsWith("nu"))
                {
                    var femaleMatch = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains("nu") || s.MaDanhMuc == 5).ToList();
                    if (femaleMatch.Any()) query = femaleMatch;
                }
                else if (noAccent.Contains(" nam") || noAccent.EndsWith("nam"))
                {
                    var maleMatch = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains("nam")).ToList();
                    if (maleMatch.Any()) query = maleMatch;
                }

                // Lọc theo ngân sách (dưới 300k, dưới 500k, trên 500k...)
                string priceNote = "";
                var underMatch = Regex.Match(noAccent, @"(duoi|re hon|<)\s*(\d+)\s*k");
                if (underMatch.Success && int.TryParse(underMatch.Groups[2].Value, out int maxK))
                {
                    decimal maxPrice = maxK * 1000m;
                    query = query.Where(s => s.GiaBan <= maxPrice);
                    priceNote = $" tầm giá dưới {maxPrice:N0}đ";
                }
                else if (noAccent.Contains("re") || noAccent.Contains("gia tot"))
                {
                    query = query.OrderBy(s => s.GiaBan);
                    priceNote = " giá tốt nhất";
                }

                // Ưu tiên khớp màu sắc / từ khóa cụ thể trong tên SP
                string[] colorKeys = { "trang", "den", "xanh", "be", "kem", "nau", "hong", "xam", "caro", "ke soc", "oxford", "linen" };
                foreach (var ck in colorKeys)
                {
                    if (noAccent.Contains(ck))
                    {
                        var matchedColor = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains(ck)).ToList();
                        if (matchedColor.Any()) query = matchedColor;
                    }
                }

                var picks = query.Take(3).ToList();
                if (!picks.Any())
                {
                    picks = allProducts.OrderBy(s => s.GiaBan).Take(3).ToList();
                    return Json(new
                    {
                        blocked = false,
                        reply = $"Mình chưa thấy mẫu nào khớp chính xác 100% yêu cầu đó, nhưng dưới đây là 3 mẫu {catLabel} giá tốt tại ShopViet để {customerName} tham khảo nhé:",
                        products = picks.Select(p => new { id = p.MaSanPham, ten = p.TenSanPham, gia = p.GiaBan, anh = p.HinhAnh, url = $"/Shop/ChiTiet/{p.MaSanPham}" }),
                        suggestions = new[] { "Áo sơ mi nam", "Váy đầm dưới 500k", "Tư vấn chọn Size" }
                    });
                }

                return Json(new
                {
                    blocked = false,
                    reply = $"Dạ, ShopViet gợi ý cho {customerName} 3 mẫu {catLabel}{priceNote} đang có sẵn đủ Size nhé! Bạn bấm trực tiếp vào sản phẩm bên dưới để chọn Size & đặt mua:",
                    products = picks.Select(p => new { id = p.MaSanPham, ten = p.TenSanPham, gia = p.GiaBan, anh = p.HinhAnh, url = $"/Shop/ChiTiet/{p.MaSanPham}" }),
                    suggestions = new[] { "60kg mặc size gì?", "Cho mình xin Voucher", "Phí ship bao nhiêu?" }
                });
            }

            // 4. CHÀO HỎI TỰ NHIÊN
            if (Regex.IsMatch(noAccent, @"(^|\s)(chao|hi|hello|alo|shop oi|co ai khong|hey)(\s|$)"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = $"Chào {customerName}! Mình là Trợ lý mua sắm ShopViet. Bạn đang muốn tìm áo sơ mi, quần jean, váy đầm hay cần tư vấn chọn Size theo cân nặng cứ nhắn tự nhiên cho mình nhé!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Tôi muốn mua áo sơ mi", "Tìm váy đầm dưới 500k", "60kg mặc size gì?" }
                });
            }

            // 5. HỎI VỀ SIZE CHUNG
            if (noAccent.Contains("size") || noAccent.Contains("kich co") || noAccent.Contains("mac vua"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = "Bảng Size chuẩn ShopViet: S (45–52kg), M (53–62kg), L (63–72kg), XL (73–82kg). Bạn nhắn cho mình cân nặng (VD: \"65kg mặc size gì\") để mình tính chính xác cả Size Áo lẫn Size Quần nhé!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "55kg mặc size gì?", "68kg mặc size gì?", "Chính sách đổi Size" }
                });
            }

            // 6. HỎI VỀ MÃ GIẢM GIÁ / FLASH SALE
            if (noAccent.Contains("voucher") || noAccent.Contains("ma giam") || noAccent.Contains("khuyen mai") || noAccent.Contains("sale"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = "Hiện ShopViet có 2 mã giảm giá nhập tại Giỏ hàng: SHOPVIET20 (-20K đơn từ 200K) và FREESHIP50 (-50K đơn từ 500K). Ngoài ra còn có Flash Sale 3 khung giờ 09:00, 12:00 và 18:00 mỗi ngày!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Tôi muốn mua đồ", "Thời gian giao hàng" }
                });
            }

            // 7. ĐỔI TRẢ / HỦY ĐƠN / GIAO HÀNG / THANH TOÁN
            if (noAccent.Contains("doi tra") || noAccent.Contains("doi size") || noAccent.Contains("huy don"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = "ShopViet hỗ trợ Đổi Size miễn phí trong 7 ngày tại mục Đơn Mua. Với đơn đang ở trạng thái Chờ xác nhận, bạn có thể bấm Hủy đơn bất cứ lúc nào mà không bắt buộc nhập lý do nhé!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Thời gian giao hàng", "Gợi ý đồ bán chạy" }
                });
            }

            if (noAccent.Contains("giao hang") || noAccent.Contains("ship") || noAccent.Contains("bao lau") || noAccent.Contains("thanh toan") || noAccent.Contains("vietqr") || noAccent.Contains("cod"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = "ShopViet giao nhanh 24H nội thành và 2–3 ngày toàn quốc (Freeship đơn từ 500K). Bạn có thể chọn thanh toán khi nhận hàng (COD) hoặc quét mã chuyển khoản VietQR MB Bank cực tiện!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Tôi muốn mua đồ", "Cho mình xin Voucher" }
                });
            }

            // 8. CẢM ƠN / TẠM BIỆT
            if (noAccent.Contains("cam on") || noAccent.Contains("thank") || noAccent.Contains("tuyet voi") || noAccent.Contains("ok") || noAccent.Contains("bye") || noAccent.Contains("tam biet"))
            {
                return Json(new
                {
                    blocked = false,
                    reply = $"Không có gì ạ! Chúc {customerName} chọn được những bộ đồ thật ưng ý tại ShopViet. Cần tìm mẫu nào cứ nhắn mình tiếp nhé!",
                    products = Array.Empty<object>(),
                    suggestions = new[] { "Gợi ý đồ bán chạy", "Xem mã giảm giá" }
                });
            }

            // 9. PHẢN HỒI THÔNG MINH CHO CÂU HỎI TỰ DO (KHÔNG LẶP CỨNG NHẮC)
            return Json(new
            {
                blocked = false,
                reply = $"Mình đã nhận câu hỏi của {customerName}! Bạn có thể nhắn rõ hơn món đồ bạn muốn tìm (VD: \"mua áo sơ mi trắng\", \"quần jean dưới 500k\", \"váy đầm đi tiệc\") hoặc cân nặng để mình chọn Size giúp nhé!",
                products = Array.Empty<object>(),
                suggestions = new[] { "Mua áo sơ mi nam", "Tìm váy đầm nữ", "60kg mặc size gì?", "Cho mình xin Voucher" }
            });
        }
    }
}
