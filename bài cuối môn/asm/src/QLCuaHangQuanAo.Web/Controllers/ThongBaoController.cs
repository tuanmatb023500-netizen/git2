using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;

namespace QLCuaHangQuanAo.Web.Controllers
{
    public class StaffNotificationItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Audience { get; set; } = "STAFF"; // STAFF | CUSTOMER
        public int? MaKhachHang { get; set; }
        public string? SoDienThoai { get; set; }
        public string Loai { get; set; } = "DON_MOI"; // DON_MOI | HUY_DON | CAP_NHAT_DON
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public int MaHoaDon { get; set; }
        public string SoHoaDon { get; set; } = string.Empty;
        public DateTime ThoiGian { get; set; } = DateTime.Now;
        public List<string> ReadByUsers { get; set; } = new();
    }

    public static class StaffNotificationHub
    {
        private static readonly object _lock = new();

        private static string GetFilePath(string contentRootPath)
        {
            string dir = Path.Combine(contentRootPath, "App_Data");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, "staff_notifications.json");
        }

        public static List<StaffNotificationItem> LoadAll(string contentRootPath)
        {
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                if (!File.Exists(path)) return new List<StaffNotificationItem>();
                try
                {
                    var list = JsonSerializer.Deserialize<List<StaffNotificationItem>>(File.ReadAllText(path)) ?? new();
                    return list.OrderByDescending(x => x.ThoiGian).ToList();
                }
                catch
                {
                    return new List<StaffNotificationItem>();
                }
            }
        }

        private static void SaveItem(string contentRootPath, StaffNotificationItem item)
        {
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                List<StaffNotificationItem> list = new();
                if (File.Exists(path))
                {
                    try { list = JsonSerializer.Deserialize<List<StaffNotificationItem>>(File.ReadAllText(path)) ?? new(); }
                    catch { list = new(); }
                }

                list.Insert(0, item);
                if (list.Count > 80)
                {
                    list = list.Take(80).ToList();
                }

                File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
        }

        public static void Push(string contentRootPath, string loai, string tieuDe, string noiDung, int maHoaDon, string soHoaDon)
        {
            PushToStaff(contentRootPath, loai, tieuDe, noiDung, maHoaDon, soHoaDon);
        }

        public static void PushToStaff(string contentRootPath, string loai, string tieuDe, string noiDung, int maHoaDon, string soHoaDon, string? actorUsername = null)
        {
            var readList = new List<string>();
            if (!string.IsNullOrWhiteSpace(actorUsername))
            {
                readList.Add(actorUsername);
            }

            SaveItem(contentRootPath, new StaffNotificationItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Audience = "STAFF",
                Loai = loai,
                TieuDe = tieuDe,
                NoiDung = noiDung,
                MaHoaDon = maHoaDon,
                SoHoaDon = soHoaDon,
                ThoiGian = DateTime.Now,
                ReadByUsers = readList
            });
        }

        public static void PushToCustomer(string contentRootPath, int? maKhachHang, string? soDienThoai, string loai, string tieuDe, string noiDung, int maHoaDon, string soHoaDon)
        {
            SaveItem(contentRootPath, new StaffNotificationItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Audience = "CUSTOMER",
                MaKhachHang = maKhachHang,
                SoDienThoai = soDienThoai?.Trim(),
                Loai = loai,
                TieuDe = tieuDe,
                NoiDung = noiDung,
                MaHoaDon = maHoaDon,
                SoHoaDon = soHoaDon,
                ThoiGian = DateTime.Now,
                ReadByUsers = new List<string>()
            });
        }

        public static void MarkRead(string contentRootPath, string userKey, string? notificationId)
        {
            if (string.IsNullOrWhiteSpace(userKey)) return;
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                if (!File.Exists(path)) return;

                List<StaffNotificationItem> list;
                try { list = JsonSerializer.Deserialize<List<StaffNotificationItem>>(File.ReadAllText(path)) ?? new(); }
                catch { return; }

                bool changed = false;
                foreach (var item in list)
                {
                    if (string.IsNullOrWhiteSpace(notificationId) || notificationId == "all" || item.Id == notificationId)
                    {
                        item.ReadByUsers ??= new List<string>();
                        if (!item.ReadByUsers.Any(u => string.Equals(u, userKey, StringComparison.OrdinalIgnoreCase)))
                        {
                            item.ReadByUsers.Add(userKey);
                            changed = true;
                        }
                    }
                }

                if (changed)
                {
                    File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
                }
            }
        }
    }

    public class ThongBaoController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly NguoiDungDAL _nguoiDungDAL;
        private readonly KhachHangDAL _khachHangDAL;

        public ThongBaoController(IWebHostEnvironment env, NguoiDungDAL nguoiDungDAL, KhachHangDAL khachHangDAL)
        {
            _env = env;
            _nguoiDungDAL = nguoiDungDAL;
            _khachHangDAL = khachHangDAL;
        }

        private async Task<(bool IsAuth, bool IsStaff, string UserKey, int? MaKhachHang, string? Phone)> ResolveRecipientAsync()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                bool isStaff = User.IsInRole("Admin") || User.IsInRole("NhanVien") || User.IsInRole("QuanLyKho");
                string uname = User.FindFirstValue("Username")
                    ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.Identity.Name
                    ?? "user";

                if (isStaff)
                {
                    return (true, true, "staff_" + uname, null, null);
                }

                int? maKh = null;
                string? phone = null;
                if (int.TryParse(User.FindFirstValue("MaKhachHang"), out int claimKh) && claimKh > 0)
                {
                    maKh = claimKh;
                }
                else if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int uid) && uid > 0)
                {
                    var u = await _nguoiDungDAL.LayTheoIdAsync(uid);
                    maKh = u?.MaKhachHang;
                    phone = u?.SoDienThoai;
                }

                if (maKh.HasValue)
                {
                    var kh = await _khachHangDAL.LayTheoIdAsync(maKh.Value);
                    if (!string.IsNullOrWhiteSpace(kh?.SoDienThoai)) phone = kh.SoDienThoai;
                }

                return (true, false, "cust_" + uname, maKh, phone?.Trim());
            }

            string? guestPhone = HttpContext.Session.GetString("LAST_ORDER_PHONE");
            if (!string.IsNullOrWhiteSpace(guestPhone))
            {
                return (true, false, "guest_" + guestPhone.Trim(), null, guestPhone.Trim());
            }

            return (false, false, "", null, null);
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> DanhSach()
        {
            var rec = await ResolveRecipientAsync();
            if (!rec.IsAuth)
            {
                return Json(new { isAuthenticated = false, unreadCount = 0, items = Array.Empty<object>() });
            }

            var all = StaffNotificationHub.LoadAll(_env.ContentRootPath);
            List<StaffNotificationItem> filtered;

            if (rec.IsStaff)
            {
                filtered = all.Where(n => string.IsNullOrEmpty(n.Audience) || n.Audience == "STAFF").ToList();
            }
            else
            {
                filtered = all.Where(n =>
                    n.Audience == "CUSTOMER" &&
                    ((rec.MaKhachHang.HasValue && n.MaKhachHang == rec.MaKhachHang.Value) ||
                     (!string.IsNullOrWhiteSpace(rec.Phone) && string.Equals(n.SoDienThoai, rec.Phone, StringComparison.OrdinalIgnoreCase))))
                    .ToList();
            }

            var items = filtered.Take(15).Select(n =>
            {
                bool isRead = n.ReadByUsers != null && n.ReadByUsers.Any(u => string.Equals(u, rec.UserKey, StringComparison.OrdinalIgnoreCase));
                string targetUrl = rec.IsStaff
                    ? (n.MaHoaDon > 0 ? $"/HoaDon/ChiTiet/{n.MaHoaDon}" : "/HoaDon")
                    : (n.Loai == "HUY_DON" ? "/Shop/DonMua?trangThai=%C4%90%C3%A3%20h%E1%BB%A7y" : "/Shop/DonMua");

                return new
                {
                    id = n.Id,
                    loai = n.Loai,
                    tieuDe = n.TieuDe,
                    noiDung = n.NoiDung,
                    maHoaDon = n.MaHoaDon,
                    soHoaDon = n.SoHoaDon,
                    thoiGian = n.ThoiGian.ToString("HH:mm dd/MM/yyyy"),
                    daDoc = isRead,
                    link = targetUrl
                };
            }).ToList();

            int unreadCount = filtered.Count(n => n.ReadByUsers == null || !n.ReadByUsers.Any(u => string.Equals(u, rec.UserKey, StringComparison.OrdinalIgnoreCase)));
            return Json(new { isAuthenticated = true, unreadCount, items });
        }

        [HttpPost]
        public async Task<IActionResult> DanhDauDaDoc(string? id)
        {
            var rec = await ResolveRecipientAsync();
            if (rec.IsAuth)
            {
                StaffNotificationHub.MarkRead(_env.ContentRootPath, rec.UserKey, id);
            }
            return Json(new { success = true });
        }
    }
}
