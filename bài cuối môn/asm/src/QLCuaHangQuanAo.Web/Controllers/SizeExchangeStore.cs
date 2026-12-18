using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QLCuaHangQuanAo.Web.Controllers
{
    public class SizeExchangeRequest
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public int MaHoaDon { get; set; }
        public int MaChiTiet { get; set; }
        public string SoHoaDon { get; set; } = string.Empty;
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public string SizeCu { get; set; } = string.Empty;
        public string SizeMoi { get; set; } = string.Empty;
        public string MauCu { get; set; } = string.Empty;
        public string MauMoi { get; set; } = string.Empty;
        public string? LyDo { get; set; }
        public string TrangThai { get; set; } = "Chờ xác nhận"; // Chờ xác nhận | Đã xác nhận | Đã hủy
        public DateTime NgayGui { get; set; } = DateTime.Now;
        public string? NguoiXuLy { get; set; }
        public DateTime? NgayXuLy { get; set; }
    }

    public static class SizeExchangeStore
    {
        private static readonly object _lock = new();

        private static string GetFilePath(string contentRootPath)
        {
            string dir = Path.Combine(contentRootPath, "App_Data");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, "size_exchange_requests.json");
        }

        public static List<SizeExchangeRequest> LoadAll(string contentRootPath)
        {
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                if (!File.Exists(path)) return new List<SizeExchangeRequest>();
                try
                {
                    var list = JsonSerializer.Deserialize<List<SizeExchangeRequest>>(File.ReadAllText(path)) ?? new();
                    return list.OrderByDescending(x => x.NgayGui).ToList();
                }
                catch
                {
                    return new List<SizeExchangeRequest>();
                }
            }
        }

        public static List<SizeExchangeRequest> GetByOrder(string contentRootPath, int maHoaDon)
        {
            return LoadAll(contentRootPath).Where(x => x.MaHoaDon == maHoaDon).ToList();
        }

        public static void Add(string contentRootPath, SizeExchangeRequest req)
        {
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                List<SizeExchangeRequest> list = new();
                if (File.Exists(path))
                {
                    try { list = JsonSerializer.Deserialize<List<SizeExchangeRequest>>(File.ReadAllText(path)) ?? new(); }
                    catch { list = new(); }
                }

                list.Insert(0, req);
                File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
        }

        public static SizeExchangeRequest? UpdateStatus(string contentRootPath, string requestId, string newStatus, string nguoiXuLy)
        {
            lock (_lock)
            {
                string path = GetFilePath(contentRootPath);
                if (!File.Exists(path)) return null;

                List<SizeExchangeRequest> list;
                try { list = JsonSerializer.Deserialize<List<SizeExchangeRequest>>(File.ReadAllText(path)) ?? new(); }
                catch { return null; }

                var item = list.FirstOrDefault(x => x.Id == requestId);
                if (item == null) return null;

                item.TrangThai = newStatus;
                item.NguoiXuLy = nguoiXuLy;
                item.NgayXuLy = DateTime.Now;

                File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
                return item;
            }
        }
    }
}
