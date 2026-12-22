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
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache _cache;
        private const string SHOP_CART_KEY = "SHOPVIET_ONLINE_CART";

        public ShopController(
            SanPhamDAL sanPhamDAL,
            DanhMucDAL danhMucDAL,
            BanHangDAL banHangDAL,
            NguoiDungDAL nguoiDungDAL,
            KhachHangDAL khachHangDAL,
            ThongKeDAL thongKeDAL,
            IWebHostEnvironment env,
            IMemoryCache cache)
        {
            _sanPhamDAL = sanPhamDAL;
            _danhMucDAL = danhMucDAL;
            _banHangDAL = banHangDAL;
            _nguoiDungDAL = nguoiDungDAL;
            _khachHangDAL = khachHangDAL;
            _thongKeDAL = thongKeDAL;
            _env = env;
            _cache = cache;
        }

        private async Task<List<SanPhamViewModel>> LayAllActiveCachedAsync()
        {
            return await _cache.GetOrCreateAsync("SHOPVIET_ALL_ACTIVE_PRODUCTS", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(25);
                var list = await _sanPhamDAL.LayDanhSachSanPhamAsync();
                return list.Where(s => s.TrangThai).ToList();
            }) ?? new List<SanPhamViewModel>();
        }

        private async Task<List<DanhMuc>> LayDanhMucsCachedAsync()
        {
            return await _cache.GetOrCreateAsync("SHOPVIET_DANHMUCS", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return await _danhMucDAL.LayTatCaDanhMucAsync();
            }) ?? new List<DanhMuc>();
        }

        private async Task<List<ThuongHieu>> LayThuongHieusCachedAsync()
        {
            return await _cache.GetOrCreateAsync("SHOPVIET_THUONGHIEUS", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return await _danhMucDAL.LayTatCaThuongHieuAsync();
            }) ?? new List<ThuongHieu>();
        }

        private async Task<DashboardStatsViewModel> LayStatsCachedAsync()
        {
            return await _cache.GetOrCreateAsync("SHOPVIET_DASHBOARD_STATS", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return await _thongKeDAL.LayThongKeTongQuanAsync();
            }) ?? new DashboardStatsViewModel();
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

        private List<ProductReviewItem> LoadReviewsForProduct(SanPham sp)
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

            var list = all.Where(r => r.MaSanPham == sp.MaSanPham).OrderByDescending(r => r.NgayDanhGia).ToList();
            if (!list.Any())
            {
                var customerNames = new[]
                {
                    "Nguyễn Minh Anh", "Lê Hoàng Phúc", "Trần Thảo Vy", "Phạm Quốc Bảo",
                    "Đỗ Khánh Linh", "Võ Gia Huy", "Hoàng Nhật Minh", "Bùi Ngọc Hân",
                    "Đặng Anh Khoa", "Ngô Thanh Trúc", "Lý Hải Đăng", "Phan Mỹ Duyên",
                    "Trương Đức Anh", "Huỳnh Bảo Ngọc", "Cao Tuấn Kiệt", "Vương Quỳnh Như",
                    "Tạ Đình Phong", "Đinh Phương Thảo", "Dương Quang Vinh", "Châu Yến Nhi",
                    "Vũ Thị Mai Anh", "Trần Văn Nam", "Phạm Minh Tuấn", "Nguyễn Gia Bảo"
                };

                bool isPants = sp.MaDanhMuc == 3 || sp.MaDanhMuc == 4
                    || (sp.TenSanPham?.Contains("Quần", StringComparison.OrdinalIgnoreCase) ?? false);
                bool isDress = sp.MaDanhMuc == 5
                    || (sp.TenSanPham?.Contains("Váy", StringComparison.OrdinalIgnoreCase) ?? false)
                    || (sp.TenSanPham?.Contains("Đầm", StringComparison.OrdinalIgnoreCase) ?? false);
                bool isOuter = sp.MaDanhMuc == 6 || sp.MaDanhMuc == 7
                    || (sp.TenSanPham?.Contains("Khoác", StringComparison.OrdinalIgnoreCase) ?? false)
                    || (sp.TenSanPham?.Contains("Blazer", StringComparison.OrdinalIgnoreCase) ?? false);

                string[] commentPool = isPants
                    ? new[]
                    {
                        "Quần đứng form cực đẹp, vải dày vừa phải mặc đi làm hay đi chơi đều thoải mái.",
                        "Mình chọn đúng size theo bảng quy đổi của shop, ống quần lên dáng gọn chân lắm.",
                        "Đường chỉ may chắc chắn, khóa kéo mượt, giặt máy không bị xù hay phai màu.",
                        "Màu thực tế đẹp hơn ảnh, mặc cả ngày không bị bí hay nhăn nhiều.",
                        "Giao hàng nhanh, đóng gói cẩn thận. Quần mặc tôn dáng, sẽ mua thêm màu khác!",
                        "Chất vải mềm mịn, co giãn nhẹ nên ngồi làm việc rất dễ chịu.",
                        "Áp mã giảm giá của ShopViet nên giá quá hời so với chất lượng nhận được.",
                        "Mình từng đổi size một lần, shop duyệt cực nhanh và hỗ trợ rất nhiệt tình."
                    }
                    : isDress
                    ? new[]
                    {
                        "Váy lên dáng thướt tha, che khuyết điểm tốt mà chất vải rất mát tay.",
                        "Màu sắc nhẹ nhàng y hình, đường may tinh tế không có chỉ thừa.",
                        "Mặc đi tiệc hay đi làm đều sang, nhận hàng đóng gói thơm tho lịch sự.",
                        "Form chuẩn từng số đo, vải có độ rủ đẹp và không bị mỏng.",
                        "Shop tư vấn chọn size rất chuẩn, mặc vừa in không cần sửa lại.",
                        "Giao hàng siêu nhanh, chất lượng vượt mong đợi trong tầm giá này."
                    }
                    : isOuter
                    ? new[]
                    {
                        "Áo khoác dày dặn, giữ form vai rất đẹp, mặc khoác ngoài cực kỳ sang.",
                        "Lớp lót bên trong mịn mát, cúc và đường may hoàn thiện tỉ mỉ.",
                        "Màu bên ngoài rất tây, phối với áo thun hay sơ mi đều hợp.",
                        "Hàng chính hãng chuẩn form, đóng gói hộp gọn gàng giao đúng hẹn.",
                        "Mặc thời tiết se lạnh rất ấm mà không bị nặng vai, rất ưng ý!",
                        "Mua tặng người thân ai cũng khen đẹp, chắc chắn sẽ ủng hộ ShopViet tiếp."
                    }
                    : new[]
                    {
                        "Áo vải mềm thoáng mát, thấm hút mồ hôi tốt, mặc đi làm cả ngày vẫn phẳng.",
                        "Form áo trẻ trung, cổ áo đứng dáng, đường may kỹ không có chỉ thừa.",
                        "Màu sắc chuẩn y hình, giặt vài lần vẫn giữ màu đẹp không bị bai cổ.",
                        "Mình nhắn trợ lý chat của shop tư vấn cân nặng chọn size mặc vừa in luôn.",
                        "Chất vải sờ rất thích tay, áp thêm mã FREESHIP50 nên giá siêu hợp lý.",
                        "Đóng gói cẩn thận, giao hàng nhanh hơn dự kiến. Rất hài lòng với ShopViet!",
                        "Mua 2 màu khác nhau về thay đổi, màu nào lên dáng cũng rất sáng da.",
                        "Sản phẩm chính hãng, tem mác đầy đủ, sẽ giới thiệu cho bạn bè."
                    };

                var rng = new Random(sp.MaSanPham * 7919 + sp.MaDanhMuc * 131 + 17);
                int reviewCount = 2 + (sp.MaSanPham % 4); // 2 đến 5 đánh giá khác nhau mỗi sản phẩm
                var availableVariants = sp.BienTheSanPhams?.Where(b => b.SoLuongTon > 0).ToList()
                    ?? new List<BienTheSanPham>();

                var usedNames = new HashSet<int>();
                var usedComments = new HashSet<int>();
                int daysAgo = 1 + rng.Next(1, 5);

                for (int i = 0; i < reviewCount; i++)
                {
                    int nameIdx;
                    do { nameIdx = rng.Next(customerNames.Length); } while (!usedNames.Add(nameIdx) && usedNames.Count < customerNames.Length);

                    int cmtIdx;
                    do { cmtIdx = rng.Next(commentPool.Length); } while (!usedComments.Add(cmtIdx) && usedComments.Count < commentPool.Length);

                    int starRoll = rng.Next(100);
                    int soSao = starRoll < 68 ? 5 : (starRoll < 92 ? 4 : 3);

                    string phanLoai;
                    if (availableVariants.Count > 0)
                    {
                        var bt = availableVariants[rng.Next(availableVariants.Count)];
                        phanLoai = $"Size {bt.KichThuoc} - {bt.MauSac}";
                    }
                    else
                    {
                        phanLoai = isPants ? "Size 30 - Đen" : "Size M - Trắng";
                    }

                    list.Add(new ProductReviewItem
                    {
                        MaSanPham = sp.MaSanPham,
                        TenKhach = customerNames[nameIdx],
                        SoSao = soSao,
                        PhanLoai = phanLoai,
                        NoiDung = commentPool[cmtIdx],
                        NgayDanhGia = DateTime.Now.AddDays(-daysAgo).AddHours(-rng.Next(1, 20)).AddMinutes(-rng.Next(1, 55))
                    });
                    daysAgo += rng.Next(2, 7);
                }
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
            var allActive = await LayAllActiveCachedAsync();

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

            // Lọc trực tiếp từ allActive trong bộ nhớ (tránh truy vấn lặp 3.800+ biến thể lần 2 -> tăng tốc gấp 20 lần)
            IEnumerable<SanPhamViewModel> filtered = allActive;
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim().ToLowerInvariant();
                filtered = filtered.Where(s =>
                    s.TenSanPham.ToLowerInvariant().Contains(kw)
                    || s.MaSPCode.ToLowerInvariant().Contains(kw)
                    || s.BienThes.Any(b => b.MauSac.ToLowerInvariant().Contains(kw) && b.SoLuongTon > 0));
            }
            if (maDanhMuc.HasValue && maDanhMuc.Value > 0)
            {
                filtered = filtered.Where(s => s.MaDanhMuc == maDanhMuc.Value);
            }
            if (maThuongHieu.HasValue && maThuongHieu.Value > 0)
            {
                filtered = filtered.Where(s => s.MaThuongHieu == maThuongHieu.Value);
            }
            if (!string.IsNullOrWhiteSpace(mauSac))
            {
                string mauFilter = mauSac.Trim().ToLowerInvariant();
                filtered = filtered.Where(s => s.BienThes.Any(b => b.MauSac.ToLowerInvariant() == mauFilter && b.SoLuongTon > 0));
            }
            var dsSanPham = filtered.ToList();

            var standardColorList = new[] { "Đen", "Trắng", "Be", "Xanh Navy", "Xám", "Nâu" };
            var danhSachMauSac = standardColorList
                .Where(c => allActive.Any(s => s.BienThes.Any(b => string.Equals(b.MauSac?.Trim(), c, StringComparison.OrdinalIgnoreCase) && b.SoLuongTon > 0)))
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
                "gia-tang" => dsSanPham.OrderBy(s => s.GiaBan).ThenBy(s => s.MaSanPham).ToList(),
                "gia-giam" => dsSanPham.OrderByDescending(s => s.GiaBan).ThenBy(s => s.MaSanPham).ToList(),
                "moi-nhat" => dsSanPham.OrderByDescending(s => s.MaSanPham).ToList(),
                // Sắp xếp cố định theo ID xen kẽ danh mục (KHÔNG phụ thuộc tồn kho để giảm số lượng không làm mất/nhảy vị trí SP trên trang chủ)
                _ => dsSanPham.OrderBy(s => s.MaSanPham % 20).ThenBy(s => s.MaDanhMuc).ThenBy(s => s.MaSanPham).ToList()
            };

            const int pageSize = 18; // 3 hàng x 6 cột gọn gàng, chuyên nghiệp
            int totalItems = dsSanPham.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (trang < 1) trang = 1;
            if (trang > totalPages) trang = totalPages;
            var pagedSanPham = dsSanPham.Skip((trang - 1) * pageSize).Take(pageSize).ToList();

            // Chỉ hiển thị trên Trang chủ những danh mục đang hoạt động và có ít nhất 1 sản phẩm đang bán
            var allDanhMucs = await LayDanhMucsCachedAsync();
            var activeDanhMucs = allDanhMucs
                .Where(d => d.TrangThai && catImages.ContainsKey(d.MaDanhMuc))
                .ToList();

            ViewBag.DanhMucs = activeDanhMucs;
            ViewBag.ThuongHieus = await LayThuongHieusCachedAsync();
            ViewBag.CatImages = catImages;
            ViewBag.BrandImages = brandImages;
            ViewBag.BannerShowcase = bannerShowcase;
            ViewBag.FlashSale = flashSaleItems;
            ViewBag.TopSelling = (await LayStatsCachedAsync()).TopSellingProducts;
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
        public async Task<IActionResult> ChiTiet(int id, int? locSao = null, string? mau = null)
        {
            var sp = await _sanPhamDAL.LayTheoIdAsync(id);
            if (sp == null || !sp.TrangThai)
            {
                return View("KhongTonTai");
            }

            var allSameCat = (await LayAllActiveCachedAsync())
                .Where(s => s.MaDanhMuc == sp.MaDanhMuc && s.MaSanPham != sp.MaSanPham)
                .Take(5)
                .ToList();

            var reviews = LoadReviewsForProduct(sp);
            double avgStar = reviews.Any() ? Math.Round(reviews.Average(r => r.SoSao), 1) : 5.0;
            var filteredReviews = locSao.HasValue && locSao.Value >= 1 && locSao.Value <= 5
                ? reviews.Where(r => r.SoSao == locSao.Value).ToList()
                : reviews;

            ViewBag.MauChon = mau;
            ViewBag.SanPhamLienQuan = allSameCat;
            ViewBag.Reviews = filteredReviews;
            ViewBag.TotalReviews = reviews.Count;
            ViewBag.AvgStar = avgStar;
            ViewBag.LocSao = locSao;
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiDanhGia(int maSanPham, int soSao, string? phanLoai, string noiDung)
        {
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để gửi đánh giá sản phẩm!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(ChiTiet), new { id = maSanPham }) });
            }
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

            // Nếu sản phẩm chưa có trong file thì lưu các đánh giá mặc định riêng của sản phẩm đó vào trước
            if (!all.Any(r => r.MaSanPham == maSanPham))
            {
                var spRev = await _sanPhamDAL.LayTheoIdAsync(maSanPham);
                if (spRev != null)
                {
                    all.AddRange(LoadReviewsForProduct(spRev));
                }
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

            string? sdtTrim = soDienThoai?.Trim();
            string? emailTrim = email?.Trim();
            if (!string.IsNullOrWhiteSpace(sdtTrim))
            {
                if (!NguoiDungDAL.LaSoDienThoaiHopLe(sdtTrim))
                {
                    TempData["Error"] = "Số điện thoại không hợp lệ! Vui lòng nhập đúng 10 chữ số di động Việt Nam (VD: 0912345678).";
                    return RedirectToAction(nameof(HoSo));
                }
                if (await _nguoiDungDAL.KiemTraTrungSoDienThoaiAsync(sdtTrim, user.MaNguoiDung))
                {
                    TempData["Error"] = $"Số điện thoại {sdtTrim} đã được sử dụng bởi tài khoản khác!";
                    return RedirectToAction(nameof(HoSo));
                }
            }
            if (!string.IsNullOrWhiteSpace(emailTrim))
            {
                if (!NguoiDungDAL.LaEmailHopLe(emailTrim))
                {
                    TempData["Error"] = "Định dạng Email không hợp lệ! Vui lòng kiểm tra lại (VD: ten@gmail.com).";
                    return RedirectToAction(nameof(HoSo));
                }
                if (await _nguoiDungDAL.KiemTraTrungEmailAsync(emailTrim, user.MaNguoiDung))
                {
                    TempData["Error"] = $"Email {emailTrim} đã được gắn với tài khoản khác! Mỗi tài khoản chỉ được dùng 1 Email duy nhất.";
                    return RedirectToAction(nameof(HoSo));
                }
            }

            user.HoTen = hoTen.Trim();
            user.Email = emailTrim;
            user.SoDienThoai = sdtTrim;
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

        private bool DaDangNhap()
        {
            return User.Identity != null && User.Identity.IsAuthenticated;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult LaySoLuongGio()
        {
            if (!DaDangNhap())
            {
                return Json(new { count = 0 });
            }
            var cart = LayGioHangSession();
            return Json(new { count = cart.Sum(c => c.SoLuong) });
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult LayMiniCart()
        {
            if (!DaDangNhap())
            {
                return Json(new
                {
                    count = 0,
                    total = 0,
                    requireLogin = true,
                    items = Array.Empty<object>()
                });
            }
            var cart = LayGioHangSession();
            return Json(new
            {
                count = cart.Sum(c => c.SoLuong),
                total = cart.Sum(c => c.ThanhTien),
                requireLogin = false,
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
            if (!DaDangNhap())
            {
                var referer = Request.Headers["Referer"].ToString();
                var returnUrl = !string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri)
                    ? uri.PathAndQuery
                    : Url.Action(nameof(Index));
                return Json(new
                {
                    success = false,
                    requireLogin = true,
                    message = "Vui lòng đăng nhập tài khoản để thêm vào giỏ hàng và đặt mua!",
                    loginUrl = Url.Action("Login", "Auth", new { returnUrl })
                });
            }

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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để xem giỏ hàng và đặt hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
            var cart = await DongBoGioHangHopLeAsync();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatGio(int maBienThe, int soLuong)
        {
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để cập nhật giỏ hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để thao tác giỏ hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để thao tác giỏ hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
            HttpContext.Session.Remove(SHOP_CART_KEY);
            HttpContext.Session.Remove("SHOPVIET_SELECTED_IDS");
            return RedirectToAction(nameof(GioHang));
        }

        // TRANG THANH TOÁN (HỖ TRỢ CHỌN SẢN PHẨM TICK CHECKBOX TỪ GIỎ HÀNG NHƯ SHOPEE)
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ThanhToan(string? voucher, string? selectedIds)
        {
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để tiến hành đặt hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để đặt hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(GioHang)) });
            }
            // Luôn đồng bộ lại giá bán, trạng thái & tồn kho mới nhất từ CSDL trước khi tạo đơn
            var fullCart = await DongBoGioHangHopLeAsync();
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

        private bool CoQuyenXemDonHang(HoaDon hd)
        {
            if (User.IsInRole("Admin") || User.IsInRole("NhanVien") || User.IsInRole("QuanLyKho"))
                return true;
            if (int.TryParse(User.FindFirstValue("MaKhachHang"), out int khId) && khId > 0 && hd.MaKhachHang == khId)
                return true;
            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid) && uid > 0 && hd.MaNguoiDung == uid)
                return true;
            return false;
        }

        public async Task<IActionResult> DatHangThanhCong(int id)
        {
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập để xem chi tiết đơn hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(DonMua)) });
            }
            var hoaDon = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hoaDon == null || !CoQuyenXemDonHang(hoaDon))
            {
                TempData["Error"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền xem đơn hàng này!";
                return RedirectToAction(nameof(DonMua));
            }
            return View(hoaDon);
        }

        public async Task<IActionResult> DonMua(string? trangThai = "TatCa", string? sdt = null)
        {
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập tài khoản để xem và quản lý đơn mua của bạn!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(DonMua)) });
            }

            int? maKhachHang = null;
            if (int.TryParse(User.FindFirstValue("MaKhachHang"), out int khId) && khId > 0)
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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập để gửi yêu cầu đổi Size/Màu!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(DonMua)) });
            }
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(maHoaDon);
            if (hd == null || !CoQuyenXemDonHang(hd))
            {
                TempData["Error"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền thao tác đơn hàng này!";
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
            if (!DaDangNhap())
            {
                TempData["Error"] = "Vui lòng đăng nhập để hủy đơn hàng!";
                return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(DonMua)) });
            }
            var hd = await _banHangDAL.LayChiTietHoaDonAsync(id);
            if (hd == null || !CoQuyenXemDonHang(hd))
            {
                TempData["Error"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền hủy đơn hàng này!";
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

        private static bool DetectEnglish(string raw, string noAccent, string? lang)
        {
            if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase)) return true;
            // Nếu có dấu tiếng Việt rõ ràng thì là tiếng Việt
            if (Regex.IsMatch(raw, @"[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđÀÁẠẢÃÂẦẤẬẨẪĂẰẮẶẲẴÈÉẸẺẼÊỀẾỆỂỄÌÍỊỈĨÒÓỌỎÕÔỒỐỘỔỖƠỜỚỢỞỠÙÚỤỦŨƯỪỨỰỬỮỲÝỴỶỸĐ]"))
                return false;

            string[] enKeywords =
            {
                "hello", "hi", "hey", "good morning", "good afternoon", "good evening",
                "want", "buy", "looking for", "find", "search", "recommend", "suggest", "need",
                "shirt", "t-shirt", "tshirt", "tee", "polo", "jeans", "pants", "trousers", "khaki", "joggers", "sweatpants",
                "dress", "skirt", "jacket", "coat", "blazer", "hoodie", "sweater", "cardigan", "outfit", "clothes", "wear",
                "size", "weight", "height", "fit", "what size", "how much", "price", "under", "cheap", "budget",
                "black", "white", "beige", "navy", "blue", "gray", "grey", "brown", "color", "colour",
                "voucher", "coupon", "discount", "promo", "code", "sale",
                "order", "track", "shipping", "delivery", "payment", "return", "exchange", "refund", "cancel",
                "thank", "thanks", "please", "help", "work", "office", "party", "casual", "winter", "men", "women"
            };
            int enHits = 0;
            foreach (var kw in enKeywords)
            {
                if (Regex.IsMatch(noAccent, $@"(^|[\s,.!?""'()-]){Regex.Escape(kw)}($|[\s,.!?""'()-])", RegexOptions.IgnoreCase))
                    enHits++;
            }
            return enHits >= 1;
        }

        [HttpPost]
        public async Task<IActionResult> TroLyChat([FromForm] string message, [FromForm] string? lang = null)
        {
            string raw = (message ?? "").Trim();
            bool isEn = DetectEnglish(raw, RemoveDiacritics(raw.ToLowerInvariant()), lang);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "Please type your question — I'm always here to help you find the perfect outfit!"
                        : "Bạn hãy nhập điều muốn hỏi, mình luôn sẵn sàng hỗ trợ nhé!"
                });
            }

            // 1. BỘ LỌC TỪ NGỮ KHÔNG HỢP LỆ / TỤC TĨU (TIẾNG VIỆT & TIẾNG ANH)
            string lowerRaw = raw.ToLowerInvariant();
            string noAccent = RemoveDiacritics(lowerRaw);
            isEn = DetectEnglish(raw, noAccent, lang);

            string[] badPhrases =
            {
                "oc cho", "me may", "bo may", "con cho", "do cho", "suc vat", "khon nan",
                "mat day", "chet di", "thang ngu", "con ngu", "dit me", "du ma", "du me",
                "cai lon", "con cac", "cai buoi", "vkl", "vcl", "dcm", "dmm", "dm", "vl",
                "fuck", "fucking", "shit", "bitch", "asshole", "wtf", "stfu", "idiot", "stupid", "moron", "dumbass", "bastard"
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
                        // Tránh chặn nhầm chữ "cho" (Cho mình hỏi / Cho xin Voucher), "chợ", "chờ", "ngủ", "lớn", "đeo", "các"
                        bool isSafeVietnameseWord =
                            (t == "cho" && !Regex.IsMatch(lowerRaw, @"(^|[^\p{L}])(chó)($|[^\p{L}])")) ||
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
                masked = isEn
                    ? "*** (Message hidden due to inappropriate language)"
                    : "*** (Tin nhắn đã bị ẩn do chứa từ ngữ không phù hợp)";
                return Json(new
                {
                    blocked = true,
                    lang = isEn ? "en" : "vi",
                    maskedInput = masked,
                    reply = isEn
                        ? "Your message contains inappropriate language. Please keep the conversation polite so ShopViet Assistant can assist you best!"
                        : "Tin nhắn của bạn có chứa từ ngữ chưa phù hợp. Vui lòng sử dụng ngôn từ lịch sự để Trợ lý ShopViet hỗ trợ bạn tìm đồ và tư vấn tốt nhất nhé!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "Best-selling outfits", "Find men's shirts", "Size recommendation" }
                        : new[] { "Gợi ý đồ bán chạy", "Tìm áo sơ mi nam", "Tư vấn chọn Size" }
                });
            }

            string customerName = (User.Identity != null && User.Identity.IsAuthenticated && !string.IsNullOrWhiteSpace(User.Identity.Name))
                ? User.Identity.Name!
                : (isEn ? "there" : "bạn");

            // 2. TƯ VẤN SIZE TỰ ĐỘNG KHI KHÁCH NHẬP CÂN NẶNG (VD: "65kg mặc size gì", "65kg what size")
            var kgMatch = Regex.Match(noAccent, @"(\d{2,3})\s*(kg|ky|ki|can|kgs)");
            if (kgMatch.Success && int.TryParse(kgMatch.Groups[1].Value, out int kg) && kg >= 35 && kg <= 120)
            {
                string topSize = kg < 53 ? "S" : kg <= 62 ? "M" : kg <= 72 ? "L" : "XL";
                string pantSize = kg < 55 ? "29" : kg <= 63 ? "30" : kg <= 72 ? "31" : "32";
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? $"For around {kg}kg, we recommend Size {topSize} for Tops/Jackets/Dresses and Size {pantSize} for Pants/Jeans for a clean fit. If you prefer a relaxed/oversized fit, size up by 1. ShopViet offers free 7-day size exchanges!"
                        : $"Với cân nặng khoảng {kg}kg, {customerName} nên chọn Áo/Váy Size {topSize} và Quần Size {pantSize} để mặc vừa vặn nhất nhé! Nếu thích mặc rộng rãi (Oversize) bạn có thể nhích lên 1 size, ShopViet hỗ trợ đổi Size miễn phí trong 7 ngày.",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "Find men's shirts", "Find black jeans", "Get voucher codes" }
                        : new[] { "Tìm áo sơ mi đẹp", "Tìm quần jean nam", "Xem mã giảm giá" }
                });
            }

            // 3. Ý ĐỊNH TÌM / MUA SẢN PHẨM THẬT TỪ CSDL (CHỈ KHI KHÁCH THỰC SỰ HỎI SẢN PHẨM, DÙNG WORD-BOUNDARY ĐỂ KHÔNG NHẦM "chao ban" -> "ao ")
            bool wantsProduct =
                noAccent.Contains("mua") || noAccent.Contains("tim") || noAccent.Contains("goi y") ||
                noAccent.Contains("tu van do") || noAccent.Contains("phoi do") || noAccent.Contains("mac voi") ||
                noAccent.Contains("ban chay") || noAccent.Contains("mau dep") ||
                noAccent.Contains("so mi") || noAccent.Contains("somi") || noAccent.Contains("ao thun") ||
                noAccent.Contains("polo") || noAccent.Contains("jean") || noAccent.Contains("quan tay") ||
                noAccent.Contains("quan au") || noAccent.Contains("kaki") || noAccent.Contains("quan ni") ||
                noAccent.Contains("jogger") || Regex.IsMatch(noAccent, @"\b(vay|dam|ao|quan|hoodie|blazer|cardigan)\b") ||
                noAccent.Contains("di lam") || noAccent.Contains("cong so") || noAccent.Contains("di tiec") ||
                noAccent.Contains("di choi") || noAccent.Contains("mua dong") ||
                noAccent.Contains("do nam") || noAccent.Contains("do nu") || Regex.IsMatch(noAccent, @"\bduoi\s+\d") ||
                // English product intents
                noAccent.Contains("buy") || noAccent.Contains("find") || noAccent.Contains("looking for") ||
                noAccent.Contains("recommend") || noAccent.Contains("suggest") || noAccent.Contains("best-selling") ||
                Regex.IsMatch(noAccent, @"\b(shirt|t-shirt|tshirt|tee|pants|trousers|khaki|sweatpants|dress|skirt|jacket|coat|sweater|outfit|clothes|office|party)\b") ||
                Regex.IsMatch(noAccent, @"\bunder\s+\d");

            // 2.5. CHÀO HỎI & TRÒ CHUYỆN TỰ NHIÊN (KHÔNG BUNG THẺ SẢN PHẨM KHI KHÁCH CHƯA YÊU CẦU GỢI Ý)
            bool isGreeting =
                Regex.IsMatch(noAccent, @"\b(chao|xin chao|hello|hi|hey|alo|shop oi|ban oi|ad oi|admin oi|good morning|good afternoon|good evening|co ai khong)\b");
            if (isGreeting && !wantsProduct && !noAccent.Contains("voucher") && !noAccent.Contains("ma giam") && !noAccent.Contains("don hang") && !noAccent.Contains("doi size"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? $"Hello {customerName}! Welcome to ShopViet. How can I help you today? Feel free to ask about sizes, orders, vouchers, or tell me what style you're looking for!"
                        : $"Chào {customerName} nhé! Mình là Trợ lý thời trang của ShopViet. Hôm nay bạn cần mình hỗ trợ gì ạ? Bạn cứ nhắn tự nhiên về tư vấn Size, mã giảm giá, đơn hàng hoặc mẫu đồ bạn đang quan tâm nhé!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "60kg what size?", "Get voucher codes", "Return policy" }
                        : new[] { "60kg mặc size gì?", "Cho mình xin Voucher", "Chính sách đổi trả" }
                });
            }

            if (wantsProduct && !noAccent.Contains("huy don") && !noAccent.Contains("don mua") && !noAccent.Contains("lich su") && !noAccent.Contains("track") && !noAccent.Contains("cancel"))
            {
                var allProducts = await LayAllActiveCachedAsync();
                var query = allProducts.AsEnumerable();

                int? catFilter = null;
                string catLabel = isEn ? "featured fashion items" : "thời trang nổi bật";
                if (noAccent.Contains("so mi") || noAccent.Contains("somi") || noAccent.Contains("cong so") || noAccent.Contains("di lam") || noAccent.Contains("office") || noAccent.Contains("work") || (noAccent.Contains("shirt") && !noAccent.Contains("t-shirt") && !noAccent.Contains("tshirt")))
                { catFilter = 1; catLabel = isEn ? "Dress & Casual Shirts" : "Áo Sơ Mi công sở"; }
                else if (noAccent.Contains("thun") || noAccent.Contains("polo") || noAccent.Contains("phong") || noAccent.Contains("di choi") || noAccent.Contains("t-shirt") || noAccent.Contains("tshirt") || noAccent.Contains("tee") || noAccent.Contains("casual"))
                { catFilter = 2; catLabel = isEn ? "T-Shirts & Polos" : "Áo Thun & Polo"; }
                else if (noAccent.Contains("jean") || noAccent.Contains("denim"))
                { catFilter = 3; catLabel = isEn ? "Denim Jeans" : "Quần Jean / Denim"; }
                else if (noAccent.Contains("quan tay") || noAccent.Contains("quan au") || noAccent.Contains("kaki") || noAccent.Contains("trouser") || noAccent.Contains("khaki") || noAccent.Contains("chino"))
                { catFilter = 4; catLabel = isEn ? "Trousers & Khakis" : "Quần Tây & Kaki"; }
                else if (noAccent.Contains("vay") || noAccent.Contains("dam") || noAccent.Contains("di tiec") || noAccent.Contains("dress") || noAccent.Contains("skirt") || noAccent.Contains("party"))
                { catFilter = 5; catLabel = isEn ? "Dresses & Skirts" : "Váy & Đầm Nữ"; }
                else if (noAccent.Contains("khoac") || noAccent.Contains("blazer") || noAccent.Contains("bomber") || noAccent.Contains("hoodie") || noAccent.Contains("jacket") || noAccent.Contains("coat"))
                { catFilter = 6; catLabel = isEn ? "Jackets & Blazers" : "Áo Khoác & Blazer"; }
                else if (noAccent.Contains("len") || noAccent.Contains("cardigan") || noAccent.Contains("mua dong") || noAccent.Contains("lanh") || noAccent.Contains("sweater") || noAccent.Contains("winter"))
                { catFilter = 7; catLabel = isEn ? "Sweaters & Cardigans" : "Áo Len & Cardigan"; }
                else if (noAccent.Contains("quan ni") || noAccent.Contains("jogger") || noAccent.Contains("the thao") || noAccent.Contains("sweatpant"))
                { catFilter = 8; catLabel = isEn ? "Joggers & Sweatpants" : "Quần Nỉ & Jogger"; }

                if (catFilter.HasValue)
                {
                    query = query.Where(s => s.MaDanhMuc == catFilter.Value);
                }

                if (noAccent.Contains(" nu") || noAccent.EndsWith("nu") || noAccent.Contains("women") || noAccent.Contains("female") || noAccent.Contains("ladies"))
                {
                    var femaleMatch = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains("nu") || s.MaDanhMuc == 5).ToList();
                    if (femaleMatch.Any()) query = femaleMatch;
                }
                else if (noAccent.Contains(" nam") || noAccent.EndsWith("nam") || noAccent.Contains("men") || noAccent.Contains("male"))
                {
                    var maleMatch = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains("nam")).ToList();
                    if (maleMatch.Any()) query = maleMatch;
                }

                string priceNote = "";
                var underMatch = Regex.Match(noAccent, @"(duoi|re hon|under|below|<)\s*(\d+)\s*k");
                if (underMatch.Success && int.TryParse(underMatch.Groups[2].Value, out int maxK))
                {
                    decimal maxPrice = maxK * 1000m;
                    query = query.Where(s => s.GiaBan <= maxPrice);
                    priceNote = isEn ? $" under {maxPrice:N0} VND" : $" tầm giá dưới {maxPrice:N0}đ";
                }
                else if (noAccent.Contains("re") || noAccent.Contains("gia tot") || noAccent.Contains("cheap") || noAccent.Contains("budget"))
                {
                    query = query.OrderBy(s => s.GiaBan);
                    priceNote = isEn ? " at the best prices" : " giá tốt nhất";
                }

                string colorNote = "";
                var colorMap = new (string Key, string ViLabel, string EnLabel, string NameHint)[]
                {
                    ("xanh navy", "Xanh Navy", "Navy Blue", "xanh"),
                    ("navy", "Xanh Navy", "Navy Blue", "xanh"),
                    ("blue", "Xanh Navy", "Navy Blue", "xanh"),
                    ("black", "Đen", "Black", "den"),
                    ("den", "Đen", "Black", "den"),
                    ("white", "Trắng", "White", "trang"),
                    ("trang", "Trắng", "White", "trang"),
                    ("beige", "Be", "Beige", "be"),
                    ("be", "Be", "Beige", "be"),
                    ("gray", "Xám", "Gray", "xam"),
                    ("grey", "Xám", "Gray", "xam"),
                    ("xam", "Xám", "Gray", "xam"),
                    ("brown", "Nâu", "Brown", "nau"),
                    ("nau", "Nâu", "Brown", "nau")
                };
                foreach (var (ck, viLabel, enLabel, hint) in colorMap)
                {
                    if (Regex.IsMatch(noAccent, $@"(^|[\s,.!?""'()-]){Regex.Escape(ck)}($|[\s,.!?""'()-])", RegexOptions.IgnoreCase))
                    {
                        colorNote = isEn ? $" in {enLabel}" : $" màu {viLabel}";
                        var matchedName = query.Where(s => RemoveDiacritics(s.TenSanPham.ToLowerInvariant()).Contains(hint)).ToList();
                        if (matchedName.Any()) query = matchedName;
                        break;
                    }
                }

                var picks = query.Take(3).ToList();
                if (!picks.Any())
                {
                    picks = allProducts.OrderBy(s => s.GiaBan).Take(3).ToList();
                    return Json(new
                    {
                        blocked = false,
                        lang = isEn ? "en" : "vi",
                        reply = isEn
                            ? $"We couldn't find an exact match for that filter, but here are 3 great-value {catLabel} available in all 6 colors & full sizes:"
                            : $"Mình chưa thấy mẫu nào khớp chính xác 100% yêu cầu đó, nhưng dưới đây là 3 mẫu {catLabel} giá tốt đang có sẵn đủ 6 màu & đủ Size tại ShopViet để {customerName} tham khảo:",
                        products = picks.Select(p => new { id = p.MaSanPham, ten = p.TenSanPham, gia = p.GiaBan, anh = p.HinhAnh, danhMuc = p.TenDanhMuc ?? "ShopViet", url = $"/Shop/ChiTiet/{p.MaSanPham}" }),
                        suggestions = isEn
                            ? new[] { "Work outfit ideas", "Find joggers", "60kg what size?" }
                            : new[] { "Phối đồ đi làm", "Tìm quần nỉ jogger", "60kg mặc size gì?" }
                    });
                }

                bool isOutfitAsk = noAccent.Contains("phoi do") || noAccent.Contains("di lam") || noAccent.Contains("outfit") || noAccent.Contains("work");
                string stylistTip = isEn
                    ? (isOutfitAsk
                        ? $"Stylist tip: Pair {catLabel}{colorNote} with neutral tones (Black, Beige, or Navy) for a sharp, effortless look. Here are 3 top picks:"
                        : $"Here are 3 top {catLabel}{colorNote}{priceNote} in stock with full sizes & 6 colors. Tap any item below to view color photos:")
                    : (isOutfitAsk
                        ? $"Gợi ý phối đồ cho {customerName}: Kết hợp {catLabel}{colorNote} cùng tông màu trung tính (Đen/Be/Xanh Navy) sẽ cực kỳ tôn dáng và thanh lịch. Dưới đây là 3 mẫu nổi bật:"
                        : $"Dạ, ShopViet gợi ý cho {customerName} 3 mẫu {catLabel}{colorNote}{priceNote} đang có sẵn đủ Size & 6 màu chuẩn. Bạn bấm vào từng mẫu để xem ảnh màu thực tế nhé:");

                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = stylistTip,
                    products = picks.Select(p => new { id = p.MaSanPham, ten = p.TenSanPham, gia = p.GiaBan, anh = p.HinhAnh, danhMuc = p.TenDanhMuc ?? "ShopViet", url = $"/Shop/ChiTiet/{p.MaSanPham}" }),
                    suggestions = isEn
                        ? new[] { "60kg what size?", "Get voucher codes", "Return policy" }
                        : new[] { "60kg mặc size gì?", "Cho mình xin Voucher", "Chính sách đổi trả" }
                });
            }

            // 4. CHÀO HỎI TỰ NHIÊN
            if (Regex.IsMatch(noAccent, @"(^|\s)(chao|hi|hello|alo|shop oi|co ai khong|hey|good morning|good afternoon|good evening)(\s|$)"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? $"Hello {customerName}! Welcome to ShopViet Fashion Assistant. Ask me to find shirts, jeans, dresses, joggers, outfit ideas, or tell me your weight for instant size advice!"
                        : $"Chào {customerName}! Mình là Trợ lý mua sắm ShopViet. Bạn đang muốn tìm áo sơ mi, quần jean, váy đầm hay cần tư vấn chọn Size theo cân nặng cứ nhắn tự nhiên cho mình nhé!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "Work outfit ideas", "Find black joggers", "60kg what size?", "Get voucher codes" }
                        : new[] { "Phối đồ đi làm", "Tìm quần nỉ jogger", "60kg mặc size gì?", "Cho mình xin Voucher" }
                });
            }

            // 5. HỎI VỀ SIZE CHUNG
            if (noAccent.Contains("size") || noAccent.Contains("kich co") || noAccent.Contains("mac vua") || noAccent.Contains("fit"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "ShopViet Size Guide: Tops/Jackets/Dresses: S (45–52kg), M (53–62kg), L (63–72kg), XL (73–82kg) | Pants/Jeans: 29, 30, 31, 32. Tell me your weight (e.g., \"65kg what size?\") for an exact recommendation!"
                        : "Bảng Size chuẩn ShopViet: Áo/Váy/Áo khoác: S (45–52kg), M (53–62kg), L (63–72kg), XL (73–82kg) | Quần: 29, 30, 31, 32. Bạn nhắn cân nặng (VD: \"65kg mặc size gì\") để mình tính chính xác nhé!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "55kg what size?", "68kg what size?", "Return policy" }
                        : new[] { "55kg mặc size gì?", "68kg mặc size gì?", "Chính sách đổi Size" }
                });
            }

            // 6. HỎI VỀ MÃ GIẢM GIÁ / FLASH SALE
            if (noAccent.Contains("voucher") || noAccent.Contains("ma giam") || noAccent.Contains("khuyen mai") || noAccent.Contains("sale") || noAccent.Contains("coupon") || noAccent.Contains("discount") || noAccent.Contains("promo"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "Here are 2 active ShopViet voucher codes you can apply at Checkout. Click Copy below to use them right away:"
                        : "Hiện ShopViet đang có 2 mã ưu đãi độc quyền áp dụng ngay tại Giỏ hàng. Bạn bấm nút Chép mã bên dưới để dùng ngay nhé:",
                    products = Array.Empty<object>(),
                    vouchers = isEn
                        ? new[]
                        {
                            new { code = "SHOPVIET20", desc = "Save 20,000 VND on orders from 200,000 VND" },
                            new { code = "FREESHIP50", desc = "Save 50,000 VND on orders from 500,000 VND" }
                        }
                        : new[]
                        {
                            new { code = "SHOPVIET20", desc = "Giảm 20.000đ cho đơn từ 200.000đ" },
                            new { code = "FREESHIP50", desc = "Giảm 50.000đ cho đơn từ 500.000đ" }
                        },
                    suggestions = isEn
                        ? new[] { "Work outfit ideas", "Find joggers", "Shipping info" }
                        : new[] { "Phối đồ đi làm", "Tìm quần nỉ jogger", "Thời gian giao hàng" }
                });
            }

            // 7. TRA CỨU ĐƠN HÀNG / ĐỔI TRẢ / HỦY ĐƠN / GIAO HÀNG / THANH TOÁN
            if (noAccent.Contains("don hang") || noAccent.Contains("don mua") || noAccent.Contains("tra cuu") || noAccent.Contains("lich su") || noAccent.Contains("order") || noAccent.Contains("track"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "You can track your delivery status, request a free Size/Color exchange, or cancel pending orders directly in My Orders!"
                        : "Bạn có thể kiểm tra trạng thái giao hàng, yêu cầu Đổi Size/Màu hoặc Hủy đơn ngay trong mục Đơn Mua của tài khoản nhé!",
                    products = Array.Empty<object>(),
                    actionLink = new { label = isEn ? "Open My Orders" : "Mở trang Đơn Mua", url = "/Shop/DonMua" },
                    suggestions = isEn
                        ? new[] { "Return policy", "Get voucher codes" }
                        : new[] { "Chính sách đổi trả", "Cho mình xin Voucher" }
                });
            }

            if (noAccent.Contains("doi tra") || noAccent.Contains("doi size") || noAccent.Contains("huy don") || noAccent.Contains("return") || noAccent.Contains("exchange") || noAccent.Contains("refund") || noAccent.Contains("cancel"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "ShopViet offers free Size & Color exchanges within 7 days via My Orders. Pending orders can also be cancelled anytime with one click!"
                        : "ShopViet hỗ trợ Đổi Size & Đổi Màu miễn phí trong 7 ngày tại mục Đơn Mua. Với đơn đang ở trạng thái Chờ xác nhận, bạn có thể bấm Hủy đơn bất cứ lúc nào!",
                    products = Array.Empty<object>(),
                    actionLink = new { label = isEn ? "Go to My Orders" : "Đi tới Đơn Mua", url = "/Shop/DonMua" },
                    suggestions = isEn
                        ? new[] { "Shipping info", "Best-selling outfits" }
                        : new[] { "Thời gian giao hàng", "Gợi ý đồ bán chạy" }
                });
            }

            if (noAccent.Contains("giao hang") || noAccent.Contains("ship") || noAccent.Contains("bao lau") || noAccent.Contains("thanh toan") || noAccent.Contains("vietqr") || noAccent.Contains("cod") || noAccent.Contains("delivery") || noAccent.Contains("payment"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? "ShopViet delivers within 24h in-city and 2–3 days nationwide (Free shipping on orders from 500,000 VND). We accept Cash on Delivery (COD) and instant VietQR MB Bank transfer!"
                        : "ShopViet giao nhanh 24H nội thành và 2–3 ngày toàn quốc (Freeship đơn từ 500K). Bạn có thể chọn thanh toán khi nhận hàng (COD) hoặc quét mã chuyển khoản VietQR MB Bank cực tiện!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "Find men's shirts", "Get voucher codes" }
                        : new[] { "Tôi muốn mua đồ", "Cho mình xin Voucher" }
                });
            }

            // 8. CẢM ƠN / TẠM BIỆT
            if (noAccent.Contains("cam on") || noAccent.Contains("thank") || noAccent.Contains("tuyet voi") || noAccent.Contains("ok") || noAccent.Contains("bye") || noAccent.Contains("tam biet"))
            {
                return Json(new
                {
                    blocked = false,
                    lang = isEn ? "en" : "vi",
                    reply = isEn
                        ? $"You're very welcome! Wishing you a great shopping experience at ShopViet. Feel free to message me anytime!"
                        : $"Không có gì ạ! Chúc {customerName} chọn được những bộ đồ thật ưng ý tại ShopViet. Cần tìm mẫu nào cứ nhắn mình tiếp nhé!",
                    products = Array.Empty<object>(),
                    suggestions = isEn
                        ? new[] { "Best-selling outfits", "Get voucher codes" }
                        : new[] { "Gợi ý đồ bán chạy", "Xem mã giảm giá" }
                });
            }

            // 9. PHẢN HỒI THÔNG MINH CHO CÂU HỎI TỰ DO
            return Json(new
            {
                blocked = false,
                lang = isEn ? "en" : "vi",
                reply = isEn
                    ? "I got your message! Tell me what you're looking for (e.g., \"navy shirt under 400k\", \"black joggers\", \"party dress\") or share your weight so I can recommend your exact size!"
                    : $"Mình đã nhận câu hỏi của {customerName}! Bạn có thể nhắn rõ hơn món đồ bạn muốn tìm (VD: \"mua áo sơ mi trắng\", \"quần jean dưới 500k\", \"váy đầm đi tiệc\") hoặc cân nặng để mình chọn Size giúp nhé!",
                products = Array.Empty<object>(),
                suggestions = isEn
                    ? new[] { "Find men's shirts", "Find women's dresses", "60kg what size?", "Get voucher codes" }
                    : new[] { "Mua áo sơ mi nam", "Tìm váy đầm nữ", "60kg mặc size gì?", "Cho mình xin Voucher" }
            });
        }
    }
}
