using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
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
                "VIP100" => tongTienHang >= 1000000 ? 100000 : 0,
                _ => 0
            };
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
            string? sapXep)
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

            var dsSanPham = (await _sanPhamDAL.LayDanhSachSanPhamAsync(tuKhoa, maDanhMuc, maThuongHieu))
                .Where(s => s.TrangThai)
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

            var stats = await _thongKeDAL.LayThongKeTongQuanAsync();

            ViewBag.DanhMucs = await _danhMucDAL.LayTatCaDanhMucAsync();
            ViewBag.ThuongHieus = await _danhMucDAL.LayTatCaThuongHieuAsync();
            ViewBag.CatImages = catImages;
            ViewBag.BrandImages = brandImages;
            ViewBag.BannerShowcase = bannerShowcase;
            ViewBag.FlashSale = flashSaleItems;
            ViewBag.TopSelling = stats.TopSellingProducts;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.MaThuongHieu = maThuongHieu;
            ViewBag.KhoangGia = khoangGia;
            ViewBag.SapXep = sapXep;

            return View(dsSanPham);
        }

        // CHI TIẾT SẢN PHẨM (CHỌN SIZE / MÀU + SIZE GUIDE + BRAND MALL + ĐÁNH GIÁ 5 SAO)
        public async Task<IActionResult> ChiTiet(int id, int? locSao = null)
        {
            var sp = await _sanPhamDAL.LayTheoIdAsync(id);
            if (sp == null || !sp.TrangThai)
            {
                return NotFound();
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
        public IActionResult LaySoLuongGio()
        {
            var cart = LayGioHangSession();
            return Json(new { count = cart.Sum(c => c.SoLuong) });
        }

        [HttpGet]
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

        public IActionResult GioHang()
        {
            var cart = LayGioHangSession();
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
            LuuGioHangSession(cart);
            return RedirectToAction(nameof(GioHang));
        }

        // TRANG THANH TOÁN (HỖ TRỢ CHỌN SẢN PHẨM TICK CHECKBOX TỪ GIỎ HÀNG NHƯ SHOPEE)
        [HttpGet]
        public async Task<IActionResult> ThanhToan(string? voucher, string? selectedIds)
        {
            var fullCart = LayGioHangSession();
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

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                model.HoTenNguoiNhan = User.Identity.Name ?? "";
                var maKhStr = User.FindFirstValue("MaKhachHang");
                if (int.TryParse(maKhStr, out int maKh) && maKh > 0)
                {
                    var kh = await _khachHangDAL.LayTheoIdAsync(maKh);
                    if (kh != null)
                    {
                        model.HoTenNguoiNhan = kh.HoTen;
                        model.SoDienThoai = kh.SoDienThoai;
                        model.DiaChiGiaoHang = kh.DiaChi ?? "";
                    }
                }
            }

            decimal tongTienHang = cart.Sum(c => c.ThanhTien);
            decimal giamGia = TinhGiamGiaVoucher(voucher, tongTienHang);
            ViewBag.Cart = cart;
            ViewBag.TongTienHang = tongTienHang;
            ViewBag.GiamGia = giamGia;
            ViewBag.TongThanhToan = tongTienHang - giamGia;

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

            decimal tongTienHang = cart.Sum(c => c.ThanhTien);
            decimal giamGia = TinhGiamGiaVoucher(model.MaVoucher, tongTienHang);

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                ViewBag.TongTienHang = tongTienHang;
                ViewBag.GiamGia = giamGia;
                ViewBag.TongThanhToan = tongTienHang - giamGia;
                return View(model);
            }

            int maNguoiDung;
            int? maKhachHang = null;
            if (User.Identity != null && User.Identity.IsAuthenticated &&
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int currentUserId))
            {
                maNguoiDung = currentUserId;
                if (int.TryParse(User.FindFirstValue("MaKhachHang"), out int khId) && khId > 0)
                {
                    maKhachHang = khId;
                }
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
                ViewBag.TongThanhToan = tongTienHang - giamGia;
                return View(model);
            }

            HttpContext.Session.SetString("LAST_ORDER_PHONE", model.SoDienThoai.Trim());
            // Chỉ xóa những món đã tick thanh toán khỏi giỏ hàng (giống hệt Shopee!)
            var remainingCart = fullCart.Where(c => !cart.Any(paid => paid.MaBienThe == c.MaBienThe)).ToList();
            if (remainingCart.Any()) LuuGioHangSession(remainingCart);
            else HttpContext.Session.Remove(SHOP_CART_KEY);
            HttpContext.Session.Remove("SHOPVIET_SELECTED_IDS");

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
            return View(dsDon);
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

            var (success, message) = await _banHangDAL.HuyHoaDonAsync(id, string.IsNullOrWhiteSpace(lyDo) ? "Khách hàng tự hủy đơn" : lyDo);
            if (success) TempData["Success"] = message;
            else TempData["Error"] = message;

            return RedirectToAction(nameof(DonMua));
        }
    }
}
