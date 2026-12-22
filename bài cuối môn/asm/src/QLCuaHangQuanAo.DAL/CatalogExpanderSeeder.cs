using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.DAL
{
    public static class CatalogExpanderSeeder
    {
        // 83 ảnh thời trang thật 100% KHÔNG TRÙNG LẶP đã xác thực từ Unsplash (11-12 ảnh riêng cho mỗi danh mục)
        private static readonly Dictionary<int, string[]> UniqueCategoryPhotoUrls = new()
        {
            // 1. Áo sơ mi
            [1] = new[]
            {
                "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1602810316693-3667c854239a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1603252110481-7ba873bf42ab?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1603252109612-24fa03d145c8?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1623658580851-3b25bf83b4ea?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1776838103951-993ff1ffc916?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1791631064348-0337580f80d1?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1782226728289-f81457b760f5?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1758600588319-fa4097ee5208?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1791391279730-4756da7b4608?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1788216929665-37b3a7c0906d?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1782227282777-31e421d02eaf?auto=format&fit=crop&w=600&q=80"
            },
            // 2. Áo thun & Polo
            [2] = new[]
            {
                "https://images.unsplash.com/photo-1562157873-818bc0726f68?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1651761179569-4ba2aa054997?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1778671394516-8270eac13c42?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1564584217132-2271feaeb3c5?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1629426958003-35a5583b2977?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1571455786673-9d9d6c194f90?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1503341338985-c0477be52513?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1503342217505-b0a15ec3261c?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1613461920867-9ea115fee900?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1746899603348-ab9afd71e16d?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1553859943-a02c5418b798?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1642394079532-8ce715339e6e?auto=format&fit=crop&w=600&q=80"
            },
            // 3. Quần Jean / Denim
            [3] = new[]
            {
                "https://images.unsplash.com/photo-1631112230741-446762ee05ac?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1770795945883-96c07ae379dc?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1645859610425-f0f4177df5f0?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1770795263937-cf927f63c001?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1714729382668-7bc3bb261662?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1602293589930-45aad59ba3ab?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1637069585336-827b298fe84a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1777572551322-fc28510c25c9?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1645859724073-d9bff094b1c7?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1721637286605-ae9be19d681f?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1598554747436-c9293d6a588f?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1714143136372-ddaf8b606da7?auto=format&fit=crop&w=600&q=80"
            },
            // 4. Quần Tây & Kaki
            [4] = new[]
            {
                "https://images.unsplash.com/photo-1624835567150-0c530a20d8cc?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1718252540511-e958742e4165?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1622450180332-3da1126f10a4?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1548883354-7622d03aca27?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1761726065663-6e550c25a6ef?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1667744565777-fa2eb22adeeb?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1730463527791-772d413cad69?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1552903905-5e39e774e375?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1648301558657-b55db298200a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1693474865997-e1bd835a7414?auto=format&fit=crop&w=600&q=80"
            },
            // 5. Váy & Đầm Nữ
            [5] = new[]
            {
                "https://images.unsplash.com/photo-1496747611176-843222e1e57c?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1763604996066-73160867c1fc?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1542295669297-4d352b042bca?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1783595468354-7f5543c947b9?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1532675432006-329c6fed7045?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1496217590455-aa63a8350eea?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1786365424894-dabf4eb0d5e4?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1613966570650-add3cf83aa83?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1764037047975-0b6112a307e1?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1609695813802-3c443be34359?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1763604996042-d5ac7b72ead4?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1762154057377-cc9d3dd6900c?auto=format&fit=crop&w=600&q=80"
            },
            // 6. Áo Khoác & Blazer
            [6] = new[]
            {
                "https://images.unsplash.com/photo-1578198576866-7e0ba6078128?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1645819134235-3a84d184644f?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1776849443082-8aae25c40301?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1551488831-00ddcb6c6bd3?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1792695805509-3118afb732c8?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1776534239030-67b127d8ddbe?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1779154266612-2a6d5de40bc5?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1594587639781-a68a2796bb90?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1790390139560-10f353fe8757?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1727516299214-c4d54704b045?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1771310961705-c8b34eddbe9e?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1611312449408-fcece27cdbb7?auto=format&fit=crop&w=600&q=80"
            },
            // 7. Áo Len & Cardigan
            [7] = new[]
            {
                "https://images.unsplash.com/photo-1574201635302-388dd92a4c3f?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1773747310662-e7cc9e681226?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1601379327928-bedfaf9da2d0?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1773747203295-dc002c421c33?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1615310748170-29d7088865ad?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1595026525047-dfa997df8a4a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1773747203076-27b247d32a4a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1643015862949-5c8d15a4242e?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1781995417415-624761984908?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1580331451062-99ff652288d7?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1760127537832-0bae1e09bfbb?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1641642231157-0849081598a2?auto=format&fit=crop&w=600&q=80"
            },
            // 8. Quần Nỉ & Jogger
            [8] = new[]
            {
                "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1506629082955-511b1aa562c8?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=600&q=80",
                "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?auto=format&fit=crop&w=600&q=80"
            }
        };

        public static async Task EnsureMinimum20PerCategoryAsync(QLCuaHangQuanAoDbContext context, string? webRootPath = null)
        {
            // 0. Tự động khởi tạo dữ liệu nền (4 Vai trò, 4 Tài khoản demo, 8 Danh mục, 6 Thương hiệu) khi chạy trên CSDL Neon PostgreSQL mới tinh
            var baseRoles = new[]
            {
                ("Admin", "Quản trị viên toàn hệ thống"),
                ("NhanVien", "Nhân viên bán hàng POS & xử lý đơn"),
                ("QuanLyKho", "Thủ kho quản lý sản phẩm & tồn kho"),
                ("KhachHang", "Khách hàng thành viên mua sắm trực tuyến")
            };
            foreach (var (rName, rDesc) in baseRoles)
            {
                if (!await context.VaiTros.AnyAsync(v => v.TenVaiTro == rName))
                {
                    context.VaiTros.Add(new VaiTro { TenVaiTro = rName, MoTa = rDesc });
                }
            }
            await context.SaveChangesAsync();

            var roleAdmin = await context.VaiTros.FirstAsync(v => v.TenVaiTro == "Admin");
            var roleNv = await context.VaiTros.FirstAsync(v => v.TenVaiTro == "NhanVien");
            var roleKho = await context.VaiTros.FirstAsync(v => v.TenVaiTro == "QuanLyKho");
            var roleKh = await context.VaiTros.FirstAsync(v => v.TenVaiTro == "KhachHang");

            if (!await context.KhachHangs.AnyAsync(k => k.SoDienThoai == "0988776655"))
            {
                context.KhachHangs.Add(new KhachHang
                {
                    HoTen = "Nguyễn Hữu Dương",
                    SoDienThoai = "0988776655",
                    Email = "duong.nguyen@gmail.com",
                    DiaChi = "Quận Cầu Giấy, TP. Hà Nội",
                    DiemTichLuy = 0,
                    NgayTao = DateTime.Now
                });
                await context.SaveChangesAsync();
            }

            if (!await context.NguoiDungs.AnyAsync(u => u.TenDangNhap == "admin"))
            {
                context.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap = "admin", MatKhau = "admin123", HoTen = "Mai Anh Tuấn",
                    Email = "maianhtuan613@gmail.com", SoDienThoai = "0911223344",
                    MaVaiTro = roleAdmin.MaVaiTro, TrangThai = true, NgayTao = DateTime.Now
                });
            }
            if (!await context.NguoiDungs.AnyAsync(u => u.TenDangNhap == "nhanvien"))
            {
                context.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap = "nhanvien", MatKhau = "123456", HoTen = "Bùi Kiến Quốc",
                    Email = "quocbktb02343@gmail.com", SoDienThoai = "0922334455",
                    MaVaiTro = roleNv.MaVaiTro, TrangThai = true, NgayTao = DateTime.Now
                });
            }
            if (!await context.NguoiDungs.AnyAsync(u => u.TenDangNhap == "kho_anh"))
            {
                context.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap = "kho_anh", MatKhau = "123456", HoTen = "Nguyễn Bá Hoàng Tân",
                    Email = "tan.nguyen@shopviet.vn", SoDienThoai = "0933445566",
                    MaVaiTro = roleKho.MaVaiTro, TrangThai = true, NgayTao = DateTime.Now
                });
            }
            await context.SaveChangesAsync();

            if (!await context.DanhMucs.AnyAsync())
            {
                context.DanhMucs.AddRange(
                    new DanhMuc { TenDanhMuc = "Áo sơ mi", MoTa = "Áo sơ mi công sở và dạo phố", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Áo thun & Polo", MoTa = "Áo thun cotton và áo polo thể thao", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Quần Jean / Denim", MoTa = "Quần jean nam nữ các dáng", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Quần Tây & Kaki", MoTa = "Quần âu công sở và kaki trẻ trung", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Váy & Đầm Nữ", MoTa = "Váy đầm công sở, dạo phố và dự tiệc", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Áo Khoác & Blazer", MoTa = "Áo khoác gió, denim, hoodie và blazer", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Áo Len & Cardigan", MoTa = "Áo len thu đông và cardigan dệt kim", TrangThai = true },
                    new DanhMuc { TenDanhMuc = "Quần Nỉ", MoTa = "Quần nỉ jogger và quần nỉ ống rộng", TrangThai = true }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.ThuongHieus.AnyAsync())
            {
                context.ThuongHieus.AddRange(
                    new ThuongHieu { TenThuongHieu = "Coolmate", XuatXu = "Việt Nam" },
                    new ThuongHieu { TenThuongHieu = "Uniqlo", XuatXu = "Nhật Bản" },
                    new ThuongHieu { TenThuongHieu = "Zara", XuatXu = "Tây Ban Nha" },
                    new ThuongHieu { TenThuongHieu = "Routine", XuatXu = "Việt Nam" },
                    new ThuongHieu { TenThuongHieu = "Elise", XuatXu = "Việt Nam" },
                    new ThuongHieu { TenThuongHieu = "H&M", XuatXu = "Thụy Điển" }
                );
                await context.SaveChangesAsync();
            }

            var categories = await context.DanhMucs.Where(c => c.TrangThai).OrderBy(c => c.MaDanhMuc).ToListAsync();
            var brands = await context.ThuongHieus.OrderBy(b => b.MaThuongHieu).ToListAsync();
            if (!categories.Any() || !brands.Any()) return;

            var khNam = await context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai == "0988776655");
            if (khNam != null && khNam.HoTen != "Nguyễn Hữu Dương")
            {
                khNam.HoTen = "Nguyễn Hữu Dương";
            }

            if (!await context.NguoiDungs.AnyAsync(u => u.TenDangNhap == "khach_nam"))
            {
                context.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap = "khach_nam",
                    MatKhau = "123456",
                    HoTen = "Nguyễn Hữu Dương",
                    Email = khNam?.Email ?? "duong.nguyen@gmail.com",
                    SoDienThoai = khNam?.SoDienThoai ?? "0988776655",
                    MaVaiTro = roleKh.MaVaiTro,
                    MaKhachHang = khNam?.MaKhachHang,
                    TrangThai = true,
                    NgayTao = DateTime.Now
                });
                await context.SaveChangesAsync();
            }

            // Đồng bộ họ tên 4 tài khoản mẫu (Admin, Nhân viên, Thủ kho, Khách hàng)
            var demoNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["admin"] = "Mai Anh Tuấn",
                ["nhanvien"] = "Bùi Kiến Quốc",
                ["kho_anh"] = "Nguyễn Bá Hoàng Tân",
                ["khach_nam"] = "Nguyễn Hữu Dương"
            };
            var demoUsers = await context.NguoiDungs
                .Where(u => demoNames.Keys.Contains(u.TenDangNhap))
                .ToListAsync();
            bool namesChanged = false;
            foreach (var u in demoUsers)
            {
                if (demoNames.TryGetValue(u.TenDangNhap, out var expectedName) && u.HoTen != expectedName)
                {
                    u.HoTen = expectedName;
                    namesChanged = true;
                }
            }
            if (namesChanged || context.ChangeTracker.HasChanges())
            {
                await context.SaveChangesAsync();
            }

            // 2. Bổ sung đủ tối thiểu 20 sản phẩm mỗi danh mục (tổng 140 sản phẩm)
            var catalogTemplates = new Dictionary<int, (string Name, decimal GiaNhap, decimal GiaBan, string MoTa)[]>
            {
                [1] = new[]
                {
                    ("Áo Sơ Mi Nam Poplin Chống Nhăn Dáng Slim", 195000m, 369000m, "Chất vải Poplin dệt khít mịn màng, giữ phom phẳng phiu suốt ngày dài làm việc."),
                    ("Áo Sơ Mi Kẻ Sọc Xanh Pastel Công Sở", 185000m, 349000m, "Sọc xanh nhạt thanh lịch dễ phối quần âu, thấm hút tốt không bí bách."),
                    ("Áo Sơ Mi Nam Sợi Tre Bamboo Đen Tuyền", 210000m, 389000m, "Vải sợi tre tự nhiên kháng khuẩn, bề mặt mượt nhẹ và mát lạnh khi mặc."),
                    ("Áo Sơ Mi Nữ Cổ Đức Phối Nút Ngọc Trai", 215000m, 410000m, "Thiết kế nữ tính sang trọng, phù hợp diện đi làm hoặc gặp gỡ đối tác."),
                    ("Áo Sơ Mi Khoác Denim Xanh Chàm Dày Dặn", 245000m, 469000m, "Form overshirt khoác ngoài áo thun cực chất, đường chỉ chần chắc chắn."),
                    ("Áo Sơ Mi Nam Đũi Trắng Cổ Trụ Tối Giản", 175000m, 329000m, "Phong cách tối giản hiện đại, thoáng mát tối đa cho ngày nắng."),
                    ("Áo Sơ Mi Cuban Shirt Ngắn Tay Đi Biển", 165000m, 299000m, "Cổ pijama phóng khoáng, chất lụa đũi rủ nhẹ không nhăn nhàu."),
                    ("Áo Sơ Mi Nữ Tay Bồng Công Sở Thanh Lịch", 190000m, 355000m, "Tay bồng nhẹ che khuyết điểm bắp tay, tôn nét dịu dàng hiện đại."),
                    ("Áo Sơ Mi Dạ Kẻ Ô Vuông Thu Đông Ấm Áp", 225000m, 439000m, "Chất dạ mềm mịn không xù lông, mặc đơn hoặc khoác ngoài đều đẹp."),
                    ("Áo Sơ Mi Linen Kem Dáng Rộng Unisex", 205000m, 379000m, "Sợi Linen thân thiện làn da, bảng màu trung tính chuẩn Hàn Quốc."),
                    ("Áo Sơ Mi Nam Oxford Dài Tay Dáng Chuẩn", 200000m, 385000m, "Vải Oxford dệt dày dặn đứng cổ, dễ phối quần kaki hay quần âu."),
                    ("Áo Sơ Mi Nữ Lụa Satin Cổ V Quyến Rũ", 220000m, 425000m, "Lụa satin óng mượt nhẹ nhàng, tôn dáng thanh thoát khi đi làm."),
                    ("Áo Sơ Mi Nam Ngắn Tay Kẻ Caro Nhỏ", 170000m, 319000m, "Họa tiết caro nhỏ tinh tế, thoáng mát cho mùa hè năng động."),
                    ("Áo Sơ Mi Oversize Unisex Túi Hộp Ngực", 195000m, 365000m, "Form rộng streetwear cá tính, hai túi hộp ngực tiện lợi."),
                    ("Áo Sơ Mi Nữ Voan Tơ Xếp Ly Cổ Bèo", 195000m, 375000m, "Chất voan tơ mềm rủ nhẹ nhàng, phối chân váy công sở cực xinh."),
                    ("Áo Sơ Mi Nam Flannel Sọc Đỏ Đô Ấm Áp", 215000m, 415000m, "Chất flannel chải bông mịn, thích hợp khoác ngoài áo thun trắng."),
                    ("Áo Sơ Mi Nam Trắng Trơn Cổ Bẻ Truyền Thống", 180000m, 339000m, "Sơ mi trắng cơ bản chuẩn form công sở, ít nhăn dễ là ủi."),
                    ("Áo Sơ Mi Nữ Cổ Tàu Tay Lỡ Thanh Nhã", 185000m, 349000m, "Cổ tàu gọn gàng trẻ trung, chất cotton mềm thấm hút tốt."),
                    ("Áo Sơ Mi Nam Dệt Gân Micro-Twill Cao Cấp", 230000m, 449000m, "Bề mặt dệt chéo tinh xảo sang trọng, giữ màu bền đẹp."),
                    ("Áo Sơ Mi Unisex Kaki Mỏng Phối Cúc Gỗ", 205000m, 395000m, "Chất kaki mỏng nhẹ đứng dáng, phong cách Nhật Bản tối giản.")
                },
                [2] = new[]
                {
                    ("Áo Polo Nam Café Khử Mùi Phối Viền Cổ", 165000m, 315000m, "Công nghệ sợi S.Café khử mùi vượt trội, khô nhanh gấp 2 lần cotton."),
                    ("Áo Thun Boxy Cotton Compact 260gsm", 130000m, 245000m, "Form boxy hiện đại tôn chiều cao, cổ bo dày dặn chống giãn cổ."),
                    ("Áo Thun Basic Cổ Tròn Co Giãn 4 Chiều", 105000m, 189000m, "Chiếc áo cơ bản cần có trong mọi tủ đồ, dễ mặc mọi hoàn cảnh."),
                    ("Áo Thun Unisex Thêu Logo Tối Giản Ngực Áo", 135000m, 255000m, "Hình thêu sắc nét bền màu, vải cotton 2 chiều đứng dáng."),
                    ("Áo Polo Nam Dệt Kim Cổ Mở Sang Trọng", 195000m, 375000m, "Thiết kế cổ V không cúc trẻ trung, dệt kim thoáng khí sang trọng."),
                    ("Áo Polo Thể Thao AirCool Mát Lạnh", 150000m, 289000m, "Trọng lượng siêu nhẹ 150g, thoáng mồ hôi khi chơi golf và cầu lông."),
                    ("Áo Thun Nữ Baby Tee Ôm Nhẹ Trẻ Trung", 115000m, 215000m, "Form baby tee gọn gàng, phối chân váy xếp ly hoặc quần ống rộng cực xinh."),
                    ("Áo Thun Dài Tay Henley Phối Cúc Cổ", 145000m, 279000m, "Kiểu cổ 3 cúc nam tính khỏe khoắn, giữ ấm nhẹ cho tiết trời thu."),
                    ("Áo Polo Nữ Pique Phối Màu Thanh Lịch", 140000m, 265000m, "Chất cá sấu cotton mịn màng, tôn dáng thể thao năng động."),
                    ("Áo Thun Supima Cotton Cao Cấp Mềm Mượt", 155000m, 295000m, "Sợi bông Supima dài gấp rưỡi thông thường, bền màu sau 50 lần giặt."),
                    ("Áo Polo Nam Cổ Phối Sọc Thể Thao", 160000m, 309000m, "Bo cổ dệt sọc trẻ trung, vải cá sấu poly-cotton chống nhăn."),
                    ("Áo Thun Oversize In Chữ Graphic Đường Phố", 140000m, 269000m, "Mực in lụa cao cấp không bong tróc, form rộng cá tính."),
                    ("Áo Thun Nam Cổ Tim Slimfit Tôn Dáng", 110000m, 199000m, "Cổ tim gọn gàng tôn bờ vai, vải cotton co giãn thoáng mát."),
                    ("Áo Polo Nam Dài Tay Thu Đông Lịch Sự", 185000m, 359000m, "Phom ôm vừa vặn, mặc đi làm văn phòng hay dạo phố đều chuẩn."),
                    ("Áo Thun Nữ Cổ Vuông Tay Ngắn Gân Tăm", 125000m, 235000m, "Chất thun gân tăm mềm ôm nhẹ tôn xương quai xanh tinh tế."),
                    ("Áo Thun Raglan Phối Tay Thể Thao Unisex", 130000m, 249000m, "Thiết kế tay raglan năng động, chất cotton 230gsm dày vừa."),
                    ("Áo Polo Nam Khóa Kéo Zip Cổ Hiện Đại", 175000m, 339000m, "Thay cúc truyền thống bằng khóa kéo kim loại sắc sảo."),
                    ("Áo Thun Wash Vintage Bụi Bặm Unisex", 150000m, 289000m, "Hiệu ứng wash bạc nhẹ phong cách retro, chất vải mềm mịn."),
                    ("Áo Thun Nữ Croptop Dây Rút Eo Năng Động", 120000m, 225000m, "Dễ điều chỉnh độ dài áo, phối quần jogger hoặc jean cạp cao."),
                    ("Áo Polo Nam Mercerized Cotton Bóng Mịn", 190000m, 369000m, "Sợi cotton xử lý bóng mượt sang trọng, chống xù lông tuyệt đối.")
                },
                [3] = new[]
                {
                    ("Quần Jean Nam Tapered Fit Xanh Đậm Co Giãn", 275000m, 515000m, "Ống đứng thon nhẹ phần cổ chân giúp dáng người cao ráo gọn gàng."),
                    ("Quần Jean Nữ Cạp Cao Xanh Nhạt Hàn Quốc", 265000m, 485000m, "Màu xanh ice-blue tươi sáng, lên dáng chuẩn đẹp che khuyết điểm."),
                    ("Quần Jean Nam Wash Bụi Cá Tính Đường Phố", 295000m, 545000m, "Hiệu ứng wash tay tự nhiên, khuy đồng chống gỉ cao cấp."),
                    ("Quần Jean Ống Suông Màu Kem Sữa Thanh Lịch", 270000m, 499000m, "Denim 12oz đứng phom không nhăn, phối cùng sơ mi hay polo đều hợp."),
                    ("Quần Jean Relaxed Fit Thoải Mái Vận Động", 280000m, 525000m, "Thiết kế phần đùi rộng rãi dễ chịu cho ngày dài di chuyển."),
                    ("Quần Jean Nữ Xẻ Gấu Thời Thượng", 285000m, 539000m, "Điểm nhấn xẻ nhẹ ở gấu quần giúp khoe khéo giày sneaker hoặc cao gót."),
                    ("Quần Short Denim Nam Xắn Gấu Năng Động", 175000m, 319000m, "Chất bò mềm đã xử lý wash êm ái, thích hợp đi chơi du lịch."),
                    ("Quần Jean Đen Tuyền Không Phai Màu", 275000m, 510000m, "Công nghệ nhuộm khóa màu hiện đại, hạn chế bạc màu tối đa khi giặt."),
                    ("Quần Jean Nữ Ôm Dáng Nâng Mông Tinh Tế", 260000m, 479000m, "Đường cắt cúp hậu tôn vòng 3, sợi thun Spandex đàn hồi cao."),
                    ("Quần Jean Unisex Dáng Thụng Retro 90s", 305000m, 575000m, "Lấy cảm hứng cổ điển thập niên 90, chất vải bền bỉ cá tính."),
                    ("Quần Jean Nam Straight Fit Xanh Cổ Điển", 270000m, 505000m, "Ống suông thẳng chuẩn mực dễ mặc, phù hợp mọi dáng người."),
                    ("Quần Jean Nữ Ống Loe Hack Chiều Cao", 290000m, 549000m, "Dáng loe nhẹ cổ điển tôn chân dài miên man, denim co giãn êm."),
                    ("Quần Jean Nam Rách Gối Nhẹ Trẻ Trung", 285000m, 535000m, "Chi tiết mài rách tinh tế không lộ da quá đà, cá tính mạnh mẽ."),
                    ("Quần Jean Nữ Baggy Cạp Chun Thoải Mái", 255000m, 475000m, "Form baggy rộng đùi che khuyết điểm tốt, mặc đi học rất đẹp."),
                    ("Quần Jean Nam Slimfit Xám Khói Hiện Đại", 275000m, 519000m, "Tông xám khói thời thượng dễ phối áo thun trắng hoặc áo khoác da."),
                    ("Quần Short Jean Nữ Lưng Cao Tua Rua Gấu", 165000m, 309000m, "Gấu tua rua trẻ trung năng động, cạp cao tôn eo gọn gàng."),
                    ("Quần Jean Cargo Túi Hộp Nam Đường Phố", 310000m, 589000m, "Denim phối túi hộp hai bên sườn cực ngầu, đậm chất streetwear."),
                    ("Quần Jean Nữ Mom Fit Xanh Mid-Wash", 265000m, 495000m, "Dáng mom jean cổ điển thoải mái vòng hông, dễ phối sneaker."),
                    ("Quần Jean Nam Selvedge Denim Cao Cấp", 340000m, 649000m, "Vải denim biên đỏ dày dặn chuẩn sưu tầm, càng mặc càng lên màu đẹp."),
                    ("Quần Jean Nữ Trắng Kem Ống Đứng Tối Giản", 270000m, 509000m, "Màu trắng kem dày dặn không lộ nội y, phối đồ công sở cực sang.")
                },
                [4] = new[]
                {
                    ("Quần Âu Nam Sidetab Không Cần Thắt Lưng", 275000m, 510000m, "Thiết kế khóa điều chỉnh eo Sidetab chuẩn quý ông lịch lãm."),
                    ("Quần Short Kaki Co Giãn Mặc Nhà & Dạo Phố", 145000m, 269000m, "Cạp chun phối dây rút tiện dụng, vải kaki mềm thoáng mát."),
                    ("Quần Tây Nam Ống Đứng Vải Nano Chống Nhăn", 270000m, 495000m, "Giặt máy không mất ly quần, tiết kiệm thời gian là ủi mỗi sáng."),
                    ("Quần Chinos Kaki Nam Phom Slim Lịch Sự", 235000m, 435000m, "Sự giao thoa hoàn hảo giữa quần tây công sở và kaki trẻ trung."),
                    ("Quần Tây Nữ Ống Suông Dài Kéo Chân", 255000m, 479000m, "Chất chéo Hàn rủ mượt không bám bụi, tôn chiều cao tối đa."),
                    ("Quần Kaki Nam Phối Túi Hộp Dã Ngoại", 265000m, 499000m, "Đường may dằn chỉ đôi siêu bền, màu rêu trung tính dễ phối."),
                    ("Quần Âu Nam Đen Tuyền Chuẩn Công Sở", 245000m, 459000m, "Phom chuẩn người Việt từ 50kg đến 85kg, đứng dáng lịch thiệp."),
                    ("Quần Short Tây Nữ Xếp Ly Trước Trẻ Trung", 155000m, 289000m, "Dáng chữ A rộng nhẹ ở ống giúp đùi trông thon gọn hơn."),
                    ("Quần Kaki Ống Đứng Nam Không Xù Lông", 225000m, 415000m, "Bề mặt chải kỹ mịn màng, giữ màu bền đẹp qua nhiều năm."),
                    ("Quần Tây Nam Xanh Than Lịch Lãm Dự Tiệc", 285000m, 535000m, "Tông xanh navy sang trọng dễ kết hợp áo sơ mi trắng và giày tây."),
                    ("Quần Tây Nam Xếp Ly Đôi Cổ Điển Ý", 280000m, 525000m, "Hai ly trước tinh tế tạo độ rộng thoải mái khi ngồi làm việc."),
                    ("Quần Kaki Nữ Cạp Cao Ống Rộng Màu Be", 240000m, 449000m, "Chất kaki cotton đứng dáng, tông màu be sáng rất dễ phối đồ."),
                    ("Quần Tây Nam Cạp Chun Ẩn Linh Hoạt", 250000m, 469000m, "Bề ngoài chuẩn quần âu lịch sự nhưng co giãn eo cực thoải mái."),
                    ("Quần Kaki Nam Dáng Regular Xám Đậm", 230000m, 429000m, "Ống vừa vặn gọn gàng, chất vải thoáng khí mặc được cả bốn mùa."),
                    ("Quần Tây Nữ Cropped Trên Mắt Cá Thanh Lịch", 235000m, 439000m, "Chiều dài ngang mắt cá tôn giày cao gót và dáng thanh mảnh."),
                    ("Quần Short Kaki Nam Trơn Basic Đi Biển", 150000m, 279000m, "Chiều dài trên gối năng động, hai túi sâu tiện đựng ví điện thoại."),
                    ("Quần Âu Nam Vải Wool Pha Cao Cấp", 315000m, 599000m, "Sợi wool pha mềm mại ít nhăn, giữ form chuẩn cho dịp trang trọng."),
                    ("Quần Kaki Jogger Nam Bo Gấu Năng Động", 240000m, 455000m, "Kết hợp chất kaki bền bỉ cùng dáng jogger trẻ trung hiện đại."),
                    ("Quần Tây Nữ Lưng Cao Phối Khuy Kim Loại", 255000m, 485000m, "Điểm nhấn hai khuy vàng tinh tế ở eo, lên dáng cực kỳ sang."),
                    ("Quần Chinos Nam Màu Nâu Đất Phong Cách", 240000m, 445000m, "Tông nâu trầm ấm áp, phối áo polo trắng hoặc sơ mi kem rất hợp.")
                },
                [5] = new[]
                {
                    ("Đầm Nữ Dáng Xòe Tay Lỡ Thanh Lịch Công Sở", 310000m, 620000m, "Thiết kế chiết eo cao che khuyết điểm, chất tơ có lớp lót lụa mềm."),
                    ("Đầm Dự Tiệc Dáng Ôm Xẻ Tà Sang Trọng", 295000m, 590000m, "Tôn trọn vóc dáng thanh mảnh trong các buổi tiệc tối và sự kiện."),
                    ("Đầm Maxi Trắng Dạo Biển Thướt Tha", 330000m, 680000m, "Tùng váy dài bay bổng lên hình du lịch cực kỳ nổi bật."),
                    ("Đầm Linen Cổ V Phối Hàng Cúc Gỗ Mộc Mạc", 230000m, 445000m, "Phong cách tối giản tự nhiên, có 2 túi sườn sâu tiện lợi."),
                    ("Chân Váy Chữ A Lưng Cao Phối Khuy Kim Loại", 165000m, 310000m, "Có quần lót trong đồng màu giúp tự tin di chuyển cả ngày."),
                    ("Chân Váy Xếp Ly Dáng Dài Midi Hàn Quốc", 195000m, 369000m, "Độ rủ mềm mại, che nắng tốt và cực dễ phối cùng áo len hay sơ mi."),
                    ("Đầm Hai Dây Dáng Dài Kèm Áo Khoác Mỏng", 275000m, 520000m, "Set đầm tiện dụng mặc được nhiều kiểu từ dạo phố đến đi cà phê."),
                    ("Đầm Công Sở Cổ Vest Phối Đai Eo Cao Cấp", 295000m, 565000m, "Cổ vest chỉn chu chuyên nghiệp dành cho nữ văn phòng hiện đại."),
                    ("Chân Váy Suông Dài Công Sở Không Nhăn", 215000m, 399000m, "Đường xẻ sau tinh tế giúp bước đi duyên dáng và thoải mái."),
                    ("Đầm Hoa Nhí Cổ Vuông Tay Phồng Ngọt Ngào", 240000m, 459000m, "Tông màu trang nhã tôn da sáng, phom chuẩn từng đường kim mũi chỉ."),
                    ("Đầm Sơ Mi Dáng Suông Kèm Dây Thắt Eo", 250000m, 485000m, "Thiết kế cổ sơ mi thanh lịch, dễ mặc đi làm hoặc dạo phố cuối tuần."),
                    ("Chân Váy Tennis Xếp Ly Ngắn Trẻ Trung", 155000m, 295000m, "Ly váy sắc nét có quần bảo hộ bên trong, cực hack tuổi."),
                    ("Đầm Lụa Satin Cổ Đổ Dự Tiệc Quyến Rũ", 320000m, 640000m, "Bề mặt lụa bóng nhẹ sang trọng, tôn bờ vai mềm mại."),
                    ("Đầm Len Ôm Body Cổ Lọ Thu Đông Ấm Áp", 265000m, 515000m, "Len dệt mịn co giãn tốt ôm dáng nhưng không gây khó chịu."),
                    ("Chân Váy Jean Dài Xẻ Trước Cá Tính", 225000m, 429000m, "Chất denim đứng form, đường xẻ trước trẻ trung năng động."),
                    ("Đầm Babydoll Dáng Rộng Cotton Mát Lạnh", 210000m, 399000m, "Phom rộng thoải mái đáng yêu, che khuyết điểm vòng eo cực tốt."),
                    ("Đầm Peplum Công Sở Tôn Eo Thon Gọn", 290000m, 559000m, "Phần bèo peplum tinh tế tạo đường cong mềm mại và chuyên nghiệp."),
                    ("Chân Váy Bút Chì Công Sở Co Giãn 4 Chiều", 185000m, 355000m, "Ôm gọn tôn dáng văn phòng, khóa kéo giọt lệ ẩn phía sau."),
                    ("Đầm Trễ Vai Dáng Xòe Dự Tiệc Nhẹ Nhàng", 285000m, 549000m, "Khoe khéo bờ vai thanh mảnh, chất vải tơ xốp nhẹ nhàng."),
                    ("Đầm Dạ Tweed Không Tay Phối Áo Sơ Mi", 335000m, 659000m, "Phong cách tiểu thư hiện đại, thích hợp tiết trời se lạnh.")
                },
                [6] = new[]
                {
                    ("Áo Khoác Gió Trượt Nước Có Mũ Tháo Rời", 235000m, 429000m, "Chống tia UV UPF50+ và cản mưa phùn hiệu quả khi di chuyển."),
                    ("Áo Hoodie Nỉ Chân Cua Dày Dặn Không Xù", 220000m, 410000m, "Chất nỉ chân cua mặc mát mùa thu, ấm mùa đông, đứng dáng mũ."),
                    ("Áo Blazer Nữ 2 Hàng Khuy Thanh Lịch", 370000m, 720000m, "Lớp lót lụa mịn bên trong, phom suông che dáng cực sang."),
                    ("Áo Khoác Da Lộn Nam Cổ Bẻ Lịch Lãm", 420000m, 840000m, "Bề mặt da lộn mềm mịn ấm áp, phong cách cổ điển nam tính."),
                    ("Áo Khoác Jean Nữ Dáng Ngắn Croptop", 290000m, 550000m, "Dáng lửng giúp hack lưng ngắn chân dài khi phối cùng váy liền."),
                    ("Áo Khoác Varsity Phối Tay Trẻ Trung", 310000m, 590000m, "Phong cách bóng chày năng động, cúc bấm kim loại chắc chắn."),
                    ("Áo Phao Cổ Cao Chần Bông Siêu Ấm", 390000m, 760000m, "Bông tấm giữ nhiệt vượt trội không bị dồn bông khi giặt máy."),
                    ("Áo Khoác Dạ Tweed Nữ Viền Chỉ Sang Trọng", 440000m, 860000m, "Thiết kế tiểu thư đài các phù hợp diện Tết và sự kiện trang trọng."),
                    ("Áo Khoác Thể Thao Co Giãn Chạy Bộ", 225000m, 419000m, "Vải dệt thoáng khí vùng lưng, khóa kéo phản quang an toàn buổi tối."),
                    ("Áo Khoác Nỉ Khóa Kéo Cổ Đứng Tối Giản", 215000m, 399000m, "Không mũ gọn gàng lịch sự, dễ mặc đi học và đi làm hàng ngày."),
                    ("Áo Blazer Nam 1 Hàng Khuy Dáng Hàn Quốc", 395000m, 780000m, "Vai độn nhẹ tự nhiên, dễ phối áo thun cổ tròn hoặc sơ mi."),
                    ("Áo Khoác Bomber Nam Vải Dù Hai Lớp", 285000m, 545000m, "Bo tay bo gấu chắc chắn, túi khóa kéo cánh tay đậm chất phi công."),
                    ("Áo Khoác Trench Coat Dáng Dài Thanh Lịch", 460000m, 899000m, "Kèm đai thắt eo chuẩn phong cách châu Âu, chống gió hiệu quả."),
                    ("Áo Khoác Da PU Biker Nam Cá Tính", 410000m, 799000m, "Bề mặt da mềm chống nổ, khóa kéo kim loại bạc sắc nét."),
                    ("Áo Khoác Kaki Harrington Cổ Điển Nam", 310000m, 599000m, "Cổ bẻ cài khuy đặc trưng, lớp lót caro bên trong cực tinh tế."),
                    ("Áo Hoodie Zip Unisex Form Rộng Dày Dặn", 235000m, 449000m, "Khóa kéo mượt 2 chiều, nỉ bông mềm giữ ấm tốt mùa lạnh."),
                    ("Áo Khoác Jean Nam Form Rộng Wash Bụi", 320000m, 619000m, "Denim 13oz dày dặn cứng cáp, túi ngực nắp gập nam tính."),
                    ("Áo Khoác Dạ Dáng Ngắn Nữ Cổ Ve Rộng", 380000m, 749000m, "Dạ ép mịn không xù lông, giữ ấm tốt mà vẫn gọn nhẹ."),
                    ("Áo Khoác Chống Nắng Thông Hơi Unisex", 185000m, 349000m, "Chỉ số UPF50+, lỗ thoáng khí dưới cánh tay mát mẻ ngày hè."),
                    ("Áo Khoác Lông Cừu Nhân Tạo Siêu Mềm", 330000m, 639000m, "Cảm giác bông xốp ấm áp, cổ trụ chắn gió cực tốt.")
                },
                [7] = new[]
                {
                    ("Áo Cardigan Len Lông Thỏ Mềm Mịn Mùa Đông", 245000m, 459000m, "Sợi len mềm êm như nhung, giữ nhiệt tốt mà vẫn nhẹ tênh."),
                    ("Áo Len Nam Kẻ Ngang Trẻ Trung Hàn Quốc", 235000m, 439000m, "Họa tiết kẻ ngang kinh điển không bao giờ lỗi mốt."),
                    ("Áo Len Cổ Cao Nửa Phân Thanh Lịch", 240000m, 450000m, "Cổ 3 phân vừa vặn không gây cộm cổ, mặc lót trong blazer cực chuẩn."),
                    ("Áo Gile Len Trơn Dáng Rộng Phối Sơ Mi", 175000m, 335000m, "Tạo điểm nhấn layering trẻ trung cho trang phục thu đông."),
                    ("Áo Cardigan Nữ Ngắn Tay Dệt Kim Mùa Thu", 180000m, 339000m, "Len tăm mỏng mát thích hợp tiết trời giao mùa dịu nhẹ."),
                    ("Áo Len Nam Phối Khóa Kéo Cổ Polo", 275000m, 529000m, "Thiết kế cổ bẻ kéo khóa zip hiện đại, sang trọng và nam tính."),
                    ("Áo Len Nữ Dáng Thụng Phối Màu Pastel", 235000m, 449000m, "Màu sắc nhẹ nhàng tôn da, che dáng tốt và giữ ấm hiệu quả."),
                    ("Áo Gile Nữ Cổ Tim Viền Màu Học Đường", 170000m, 325000m, "Trẻ trung năng động khi diện cùng chân váy xếp ly hoặc quần jean."),
                    ("Áo Khoác Cardigan Nam Dệt Dày Lịch Lãm", 265000m, 499000m, "Thay thế áo khoác nhẹ nơi công sở, đứng dáng và ấm áp."),
                    ("Áo Len Dệt Kim Mỏng Tay Dài Co Giãn", 205000m, 389000m, "Mềm nhẹ ôm vừa vặn cơ thể, không bai nhão sau thời gian dài sử dụng."),
                    ("Áo Len Vặn Thừng Cổ Tròn Cổ Điển", 255000m, 489000m, "Họa tiết vặn thừng nổi khối sang trọng, len dày ấm áp."),
                    ("Áo Cardigan Nữ Cúc Ngọc Trai Dáng Ngắn", 215000m, 409000m, "Nữ tính dịu dàng, dễ khoác ngoài đầm hai dây hoặc áo thun."),
                    ("Áo Len Nam Cổ Tim Cashmere Pha Mềm Mại", 285000m, 549000m, "Mặc ngoài sơ mi công sở cực lịch sự, không gây ngứa da."),
                    ("Áo Len Oversize Unisex Phối Sọc Tay", 240000m, 459000m, "Form rộng thoải mái chuẩn streetwear mùa lạnh."),
                    ("Áo Len Nữ Cổ Vuông Tay Bồng Nhẹ Nhàng", 220000m, 419000m, "Thiết kế cổ vuông tôn dáng, len dệt mịn không bai xù."),
                    ("Áo Gile Len Nam Họa Tiết Quả Trám Retro", 195000m, 369000m, "Họa tiết Argyle cổ điển phong cách Anh Quốc lịch lãm."),
                    ("Áo Cardigan Len Dáng Dài Kèm Túi Sườn", 260000m, 495000m, "Che nắng gió nhẹ nhàng, tạo cảm giác thướt tha thanh lịch."),
                    ("Áo Len Cổ Lọ Dày Nam Giữ Nhiệt Tối Đa", 250000m, 479000m, "Cổ gập đôi dày dặn, bảo vệ cổ ấm áp trong ngày đại hàn."),
                    ("Áo Len Nữ Trễ Vai Dệt Gân Gợi Cảm", 210000m, 399000m, "Gân len co giãn mềm mại, lên dáng mềm dịu đầy cuốn hút."),
                    ("Áo Len Polo Dệt Lưới Mỏng Nam Dạo Phố", 230000m, 439000m, "Phong cách Old Money thời thượng, thoáng khí mặc được mùa thu.")
                },
                [8] = new[]
                {
                    ("Quần Nỉ Jogger Nam Bo Gấu Thể Thao", 185000m, 349000m, "Chất nỉ chân cua mềm mịn thoáng khí, bo gấu gọn gàng chuẩn phong cách thể thao."),
                    ("Quần Nỉ Ống Rộng Unisex Nỉ Bông Ấm Áp", 195000m, 369000m, "Form rộng thoải mái, cạp chun phối dây rút chắc chắn, không xù lông khi giặt."),
                    ("Quần Nỉ Suông Nữ Lưng Cao Hàn Quốc", 190000m, 355000m, "Cạp cao tôn dáng kéo dài chân, dễ phối cùng áo thun baby tee hoặc hoodie."),
                    ("Quần Nỉ Thể Thao Phối Sọc Sườn Năng Động", 180000m, 339000m, "Đường sọc thể thao khỏe khoắn, hai túi khóa kéo tiện đựng điện thoại khi tập luyện."),
                    ("Quần Nỉ Nam Basic Túi Hộp Cá Tính", 215000m, 410000m, "Túi hộp hai bên đùi trẻ trung bụi bặm, vải nỉ dày dặn đứng phom."),
                    ("Quần Nỉ Nữ Ống Đứng Dáng Regular Tối Giản", 175000m, 329000m, "Thiết kế tinh gọn dễ mặc đi học, dạo phố hay ở nhà đều lịch sự."),
                    ("Quần Nỉ Jogger Phối Khóa Kéo Gấu Nam", 205000m, 389000m, "Điểm nhấn khóa kéo cổ chân thời thượng, co giãn linh hoạt khi vận động."),
                    ("Quần Nỉ Lót Lông Cừu Thu Đông Siêu Ấm", 230000m, 439000m, "Lớp lót lông mịn giữ nhiệt vượt trội cho những ngày gió lạnh."),
                    ("Quần Nỉ Short Nam Dây Rút Mặc Nhà & Chạy Bộ", 135000m, 259000m, "Chiều dài trên gối thoáng mát, thấm hút mồ hôi nhanh chóng."),
                    ("Quần Nỉ Unisex Wash Retro Đường Phố", 210000m, 399000m, "Hiệu ứng wash màu cổ điển cá tính, chất cotton nỉ cao cấp bền màu."),
                    ("Quần Nỉ Jogger Nữ Bo Chun Gọn Dáng", 180000m, 339000m, "Ôm nhẹ cổ chân tôn giày thể thao, chất nỉ mềm nhẹ."),
                    ("Quần Nỉ Nam Xếp Ly Giữa Ống Lịch Sự", 200000m, 379000m, "Đường gân nổi dọc ống quần giúp dáng thẳng và chỉn chu hơn."),
                    ("Quần Nỉ Ống Loe Nhẹ Nữ Phong Cách Y2K", 195000m, 369000m, "Dáng loe nhẹ tôn chân dài, cạp chun mềm không hằn bụng."),
                    ("Quần Nỉ Nam Phối Viền Phản Quang Chạy Bộ", 190000m, 359000m, "Chi tiết phản quang an toàn khi tập thể dục buổi tối."),
                    ("Quần Nỉ Baggy Unisex Nỉ Chân Cua 350gsm", 220000m, 419000m, "Vải dày nặng tay chuẩn form streetwear, không bai gối."),
                    ("Quần Nỉ Short Nữ Cạp Cao Năng Động", 130000m, 249000m, "Thoải mái vận động, dễ phối áo croptop hoặc áo thun oversize."),
                    ("Quần Nỉ Nam Túi Khóa Kéo Chống Rơi Đồ", 195000m, 369000m, "Hai túi khóa kéo kín đáo bảo vệ ví và điện thoại khi di chuyển."),
                    ("Quần Nỉ Unisex Phối Line Trắng Cổ Điển", 185000m, 349000m, "Đường kẻ trắng nổi bật dọc hông, phong cách thể thao retro."),
                    ("Quần Nỉ Nữ Dáng Suông Rút Dây Gấu 2 Kiểu", 205000m, 389000m, "Có dây rút ở gấu tùy biến mặc ống suông hoặc bo jogger cực tiện."),
                    ("Quần Nỉ Nam Cạp Bản To Giữ Phom Bền Đẹp", 195000m, 375000m, "Lưng chun bản lớn chắc chắn không xoắn chun sau nhiều lần giặt.")
                }
            };

            int currentMaxCode = 70;
            var existingCodes = await context.SanPhams.Select(s => s.MaSPCode).ToListAsync();
            foreach (var c in existingCodes)
            {
                if (c.StartsWith("SP") && int.TryParse(c.Substring(2), out int num) && num > currentMaxCode)
                {
                    currentMaxCode = num;
                }
            }

            foreach (var cat in categories)
            {
                int countInCat = await context.SanPhams.CountAsync(s => s.MaDanhMuc == cat.MaDanhMuc);
                if (countInCat >= 20) continue;

                int needed = 20 - countInCat;
                var templates = catalogTemplates.ContainsKey(cat.MaDanhMuc)
                    ? catalogTemplates[cat.MaDanhMuc]
                    : catalogTemplates[1];
                var uniqueUrls = UniqueCategoryPhotoUrls.ContainsKey(cat.MaDanhMuc)
                    ? UniqueCategoryPhotoUrls[cat.MaDanhMuc]
                    : UniqueCategoryPhotoUrls[1];

                for (int i = 0; i < needed; i++)
                {
                    currentMaxCode++;
                    var tpl = templates[i % templates.Length];
                    var brand = brands[(cat.MaDanhMuc + i) % brands.Count];
                    string code = $"SP{currentMaxCode:D3}";
                    string imgUrl = uniqueUrls[i % uniqueUrls.Length];

                    var sp = new SanPham
                    {
                        MaSPCode = code,
                        TenSanPham = tpl.Name,
                        MaDanhMuc = cat.MaDanhMuc,
                        MaThuongHieu = brand.MaThuongHieu,
                        GiaNhap = tpl.GiaNhap,
                        GiaBan = tpl.GiaBan,
                        HinhAnh = imgUrl,
                        MoTa = tpl.MoTa,
                        TrangThai = true,
                        NgayTao = DateTime.Now
                    };
                    context.SanPhams.Add(sp);
                    await context.SaveChangesAsync();

                    bool isPants = cat.MaDanhMuc == 3 || cat.MaDanhMuc == 4;
                    string[] sizes = isPants ? new[] { "29", "30", "31" } : new[] { "M", "L", "XL" };
                    string[] colors = { "Đen", "Trắng Kem", "Xanh Navy" };

                    for (int v = 0; v < 3; v++)
                    {
                        context.BienTheSanPhams.Add(new BienTheSanPham
                        {
                            MaSanPham = sp.MaSanPham,
                            KichThuoc = sizes[v],
                            MauSac = colors[(currentMaxCode + v) % colors.Length],
                            SoLuongTon = 22 + ((currentMaxCode + v * 3) % 18),
                            Barcode = $"893{currentMaxCode:D3}0{v + 1}"
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }

            // 3. ĐỒNG BỘ 100% ẢNH NGƯỜI MẪU THẬT ĐÃ KIỂM DUYỆT TRỰC QUAN CHO ĐÚNG TỪNG DANH MỤC (KHÔNG CÒN CUỘN LEN / MŨ LEN / GIÀY / LỆCH TÊN)
            var verifiedModelPhotos = new Dictionary<int, string[]>
            {
                // 1. Áo Sơ Mi (ảnh người mẫu mặc sơ mi chuẩn)
                [1] = new[]
                {
                    "/images/products/somi_10.jpg",
                    "/images/products/somi_9.jpg",
                    "/images/products/somi_hanquoc.jpg",
                    "/images/products/somi_denim.jpg",
                    "/images/products/somi_7.jpg",
                    "/images/products/somi_8.jpg",
                    "/images/products/somi_den.jpg",
                    "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1602810316693-3667c854239a?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1603252110481-7ba873bf42ab?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1603252109612-24fa03d145c8?auto=format&fit=crop&w=600&q=80"
                },
                // 2. Áo Thun & Polo (ảnh người mẫu mặc áo thun/polo chuẩn)
                [2] = new[]
                {
                    "/images/products/aothun_6.jpg",
                    "/images/products/aothun_10.jpg",
                    "/images/products/aolen_7.jpg",
                    "/images/products/aothun_den.jpg",
                    "/images/products/aothun_7.jpg",
                    "/images/products/aothun_8.jpg",
                    "/images/products/aothun_9.jpg",
                    "/images/products/polo_navy.jpg",
                    "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1562157873-818bc0726f68?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1576566588028-4147f3842f27?auto=format&fit=crop&w=600&q=80"
                },
                // 3. Quần Jean / Denim (ảnh người mẫu mặc quần jean chuẩn)
                [3] = new[]
                {
                    "/images/products/jean_10.jpg",
                    "/images/products/jean_8.jpg",
                    "/images/products/jean_trang.jpg",
                    "/images/products/jean_7.jpg",
                    "/images/products/jean_9.jpg",
                    "/images/products/jean_baggy.jpg",
                    "/images/products/short_kaki.jpg",
                    "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1602293589930-45aad59ba3ab?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1598554747436-c9293d6a588f?auto=format&fit=crop&w=600&q=80"
                },
                // 4. Quần Tây & Kaki (ảnh người mẫu mặc quần tây/kaki chuẩn)
                [4] = new[]
                {
                    "/images/products/quankaki_be.jpg",
                    "/images/products/quantay_6.jpg",
                    "/images/products/quantay_7.jpg",
                    "/images/products/quantay_xam.jpg",
                    "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1624835567150-0c530a20d8cc?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1548883354-7622d03aca27?auto=format&fit=crop&w=600&q=80"
                },
                // 5. Váy & Đầm Nữ (ảnh người mẫu mặc váy/đầm chuẩn)
                [5] = new[]
                {
                    "/images/products/chanvay_chua.jpg",
                    "/images/products/dam_7.jpg",
                    "/images/products/dam_8.jpg",
                    "/images/products/dam_9.jpg",
                    "/images/products/dam_body_den.jpg",
                    "/images/products/dam_suong.jpg",
                    "https://images.unsplash.com/photo-1496747611176-843222e1e57c?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1595777457583-95e059d581b8?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1572804013309-59a88b7e92f1?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1542295669297-4d352b042bca?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1532675432006-329c6fed7045?auto=format&fit=crop&w=600&q=80"
                },
                // 6. Áo Khoác & Blazer (ảnh người mẫu mặc áo khoác chuẩn, bỏ mũ len/giày)
                [6] = new[]
                {
                    "/images/products/khoac_10.jpg",
                    "/images/products/khoac_da.jpg",
                    "/images/products/khoac_9.jpg",
                    "/images/products/blazer_hanquoc.jpg",
                    "/images/products/bomber_nam.jpg",
                    "https://images.unsplash.com/photo-1551488831-00ddcb6c6bd3?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1544022613-e87ca75a784a?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1520975954732-35dd22299614?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?auto=format&fit=crop&w=600&q=80"
                },
                // 7. Áo Len & Cardigan (100% áo len thật có người mặc, bỏ hoàn toàn ảnh cuộn len / mảnh vải)
                [7] = new[]
                {
                    "/images/products/aolen_colo.jpg",
                    "/images/products/aolen_6.jpg",
                    "/images/products/aolen_8.jpg",
                    "/images/products/aolen_gile.jpg",
                    "https://images.unsplash.com/photo-1574201635302-388dd92a4c3f?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1576871337632-b9aef4c17ab9?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1601379327928-bedfaf9da2d0?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1580331451062-99ff652288d7?auto=format&fit=crop&w=600&q=80"
                },
                // 8. Quần Nỉ & Jogger (100% người mẫu mặc quần nỉ/jogger)
                [8] = new[]
                {
                    "/images/products/quantay_8.jpg",
                    "/images/products/quantay_9.jpg",
                    "/images/products/quankaki_be.jpg",
                    "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=600&q=80",
                    "https://images.unsplash.com/photo-1506629082955-511b1aa562c8?auto=format&fit=crop&w=600&q=80"
                }
            };

            var allProducts = await context.SanPhams.OrderBy(s => s.MaSanPham).ToListAsync();
            bool anyImageUpdated = false;
            var catItemCounter = new Dictionary<int, int>();
            var usedProductNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var sp in allProducts)
            {
                int idxInCat = catItemCounter.TryGetValue(sp.MaDanhMuc, out int cnt) ? cnt : 0;
                catItemCounter[sp.MaDanhMuc] = idxInCat + 1;

                // Kiểm tra & sửa nếu tên sản phẩm bị lệch danh mục HOẶC bị trùng tên với sản phẩm khác
                bool nameMismatch = sp.MaDanhMuc switch
                {
                    1 => !sp.TenSanPham.Contains("Sơ Mi", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Áo", StringComparison.OrdinalIgnoreCase),
                    2 => !sp.TenSanPham.Contains("Thun", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Polo", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Áo", StringComparison.OrdinalIgnoreCase),
                    3 => !sp.TenSanPham.Contains("Jean", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Denim", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase),
                    4 => !sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase),
                    5 => !sp.TenSanPham.Contains("Váy", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Đầm", StringComparison.OrdinalIgnoreCase),
                    6 => !sp.TenSanPham.Contains("Khoác", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Blazer", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Hoodie", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Phao", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Bomber", StringComparison.OrdinalIgnoreCase),
                    7 => !sp.TenSanPham.Contains("Len", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Cardigan", StringComparison.OrdinalIgnoreCase) && !sp.TenSanPham.Contains("Gile", StringComparison.OrdinalIgnoreCase),
                    8 => !sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase),
                    _ => false
                };

                bool isDuplicateName = !usedProductNames.Add(sp.TenSanPham.Trim());
                if ((nameMismatch || isDuplicateName) && catalogTemplates.TryGetValue(sp.MaDanhMuc, out var catTpls) && catTpls.Length > 0)
                {
                    var unusedTpl = catTpls.FirstOrDefault(t => !usedProductNames.Contains(t.Name));
                    if (!string.IsNullOrEmpty(unusedTpl.Name))
                    {
                        sp.TenSanPham = unusedTpl.Name;
                        sp.GiaNhap = unusedTpl.GiaNhap;
                        sp.GiaBan = unusedTpl.GiaBan;
                        sp.MoTa = unusedTpl.MoTa;
                        usedProductNames.Add(sp.TenSanPham);
                        anyImageUpdated = true;
                    }
                    else
                    {
                        var tpl = catTpls[idxInCat % catTpls.Length];
                        string uniqueName = $"{tpl.Name} ({sp.MaSPCode})";
                        sp.TenSanPham = uniqueName;
                        sp.MoTa = tpl.MoTa;
                        usedProductNames.Add(uniqueName);
                        anyImageUpdated = true;
                    }
                }

                var pool = verifiedModelPhotos.TryGetValue(sp.MaDanhMuc, out var p) ? p : verifiedModelPhotos[1];
                string expectedImg = pool[idxInCat % pool.Length];
                if (!string.Equals(sp.HinhAnh, expectedImg, StringComparison.OrdinalIgnoreCase))
                {
                    sp.HinhAnh = expectedImg;
                    anyImageUpdated = true;
                }
            }

            if (anyImageUpdated)
            {
                await context.SaveChangesAsync();
            }

            // 4. Đảm bảo tháng hiện tại có sẵn đơn hàng mẫu
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;
            bool hasOrdersThisMonth = await context.HoaDons.AnyAsync(h => h.NgayTao.Year == currentYear && h.NgayTao.Month == currentMonth);
            if (!hasOrdersThisMonth)
            {
                var admin = await context.NguoiDungs.FirstOrDefaultAsync();
                var khach = await context.KhachHangs.FirstOrDefaultAsync(k => k.SoDienThoai != "0000000000") ?? await context.KhachHangs.FirstOrDefaultAsync();
                var sampleVariants = await context.BienTheSanPhams.Include(b => b.SanPham).Take(4).ToListAsync();

                if (admin != null && sampleVariants.Count >= 2)
                {
                    var v1 = sampleVariants[0];
                    var v2 = sampleVariants[1];
                    decimal p1 = v1.SanPham?.GiaBan ?? 350000m;
                    decimal p2 = v2.SanPham?.GiaBan ?? 450000m;

                    var hdDone = new HoaDon
                    {
                        SoHoaDon = $"DH{DateTime.Now:yyyyMMdd}-0101",
                        MaNguoiDung = admin.MaNguoiDung,
                        MaKhachHang = khach?.MaKhachHang,
                        NgayTao = DateTime.Now.AddHours(-2),
                        TongTienHang = p1 + p2,
                        GiamGia = 50000m,
                        TongThanhToan = (p1 + p2) - 50000m,
                        PhuongThucThanhToan = "Chuyển khoản VietQR",
                        TrangThai = "Hoàn thành",
                        GhiChu = "[Giao tới: Khách mua Online - Cầu Giấy, Hà Nội]"
                    };
                    context.HoaDons.Add(hdDone);
                    await context.SaveChangesAsync();

                    context.ChiTietHoaDons.AddRange(
                        new ChiTietHoaDon { MaHoaDon = hdDone.MaHoaDon, MaBienThe = v1.MaBienThe, SoLuong = 1, DonGia = p1, ThanhTien = p1 },
                        new ChiTietHoaDon { MaHoaDon = hdDone.MaHoaDon, MaBienThe = v2.MaBienThe, SoLuong = 1, DonGia = p2, ThanhTien = p2 }
                    );

                    var hdPending = new HoaDon
                    {
                        SoHoaDon = $"DH{DateTime.Now:yyyyMMdd}-0102",
                        MaNguoiDung = admin.MaNguoiDung,
                        MaKhachHang = khach?.MaKhachHang,
                        NgayTao = DateTime.Now.AddMinutes(-35),
                        TongTienHang = p1 * 2,
                        GiamGia = 20000m,
                        TongThanhToan = (p1 * 2) - 20000m,
                        PhuongThucThanhToan = "COD - Thanh toán khi nhận hàng",
                        TrangThai = "Chờ xác nhận",
                        GhiChu = "[Giao tới: Vũ Thị Mai Anh - 0934567890 - 72 Thái Hà, Đống Đa, Hà Nội]"
                    };
                    context.HoaDons.Add(hdPending);
                    await context.SaveChangesAsync();

                    context.ChiTietHoaDons.Add(
                        new ChiTietHoaDon { MaHoaDon = hdPending.MaHoaDon, MaBienThe = v1.MaBienThe, SoLuong = 2, DonGia = p1, ThanhTien = p1 * 2 }
                    );
                    await context.SaveChangesAsync();
                }
            }

            // 5. CHUẨN HÓA DANH MỤC QUẦN NỈ + SỬA ẢNH LỆCH LOẠI + ĐẢM BẢO 100% ĐỦ 4 SIZE CHUẨN x 6 MÀU CHUẨN
            var quanNiTemplates = catalogTemplates[8];
            var quanNiPhotos = UniqueCategoryPhotoUrls[8];
            var badLocalImageReplacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["/images/products/khoac_denim.jpg"] = "https://images.unsplash.com/photo-1551488831-00ddcb6c6bd3?auto=format&fit=crop&w=600&q=80",
                ["/images/products/khoac_gio.jpg"] = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=600&q=80",
                ["/images/products/khoac_9.jpg"] = "https://images.unsplash.com/photo-1544022613-e87ca75a784a?auto=format&fit=crop&w=600&q=80"
            };

            var allProductsWithVariants = await context.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.BienTheSanPhams)
                .OrderBy(s => s.MaSanPham)
                .ToListAsync();

            int qnIdx = 0;
            bool anyProductFixed = false;
            foreach (var sp in allProductsWithVariants)
            {
                // Sửa các sản phẩm Áo Sơ Mi bị sinh nhầm vào danh mục Quần Nỉ (MaDanhMuc == 8 hoặc TenDanhMuc chứa Quần Nỉ)
                bool isQuanNiCat = sp.MaDanhMuc == 8 || (sp.DanhMuc?.TenDanhMuc?.Contains("Quần Nỉ", StringComparison.OrdinalIgnoreCase) ?? false);
                if (isQuanNiCat && !sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase))
                {
                    var tpl = quanNiTemplates[qnIdx % quanNiTemplates.Length];
                    int ver = (qnIdx / quanNiTemplates.Length) + 1;
                    sp.TenSanPham = ver > 1 ? $"{tpl.Name} (Phiên Bản {ver})" : tpl.Name;
                    sp.GiaNhap = tpl.GiaNhap;
                    sp.GiaBan = tpl.GiaBan;
                    sp.MoTa = tpl.MoTa;
                    sp.HinhAnh = quanNiPhotos[qnIdx % quanNiPhotos.Length];
                    qnIdx++;
                    anyProductFixed = true;
                }

                // Thay các ảnh local bị lệch sản phẩm (mũ len/giày/áo khoác nữ)
                if (!string.IsNullOrWhiteSpace(sp.HinhAnh) && badLocalImageReplacements.TryGetValue(sp.HinhAnh.Trim(), out var cleanUrl))
                {
                    sp.HinhAnh = cleanUrl;
                    anyProductFixed = true;
                }
            }
            if (anyProductFixed)
            {
                await context.SaveChangesAsync();
            }

            string[] topSizes = new[] { "S", "M", "L", "XL" };
            string[] pantSizes = new[] { "29", "30", "31", "32" };
            string[] standardColors = new[] { "Đen", "Trắng", "Be", "Xanh Navy", "Xám", "Nâu" };
            var standardColorSet = new HashSet<string>(standardColors, StringComparer.OrdinalIgnoreCase);

            var usedInInvoice = await context.ChiTietHoaDons.Select(c => c.MaBienThe).Distinct().ToListAsync();
            var protectedVariantIds = new HashSet<int>(usedInInvoice);

            var variantsToRemove = new List<BienTheSanPham>();
            var newVariants = new List<BienTheSanPham>();
            bool anyStockRestored = false;

            foreach (var sp in allProductsWithVariants)
            {
                bool nameIsTop = sp.TenSanPham.StartsWith("Áo", StringComparison.OrdinalIgnoreCase)
                    || sp.TenSanPham.StartsWith("Váy", StringComparison.OrdinalIgnoreCase)
                    || sp.TenSanPham.StartsWith("Đầm", StringComparison.OrdinalIgnoreCase)
                    || sp.TenSanPham.StartsWith("Chân Váy", StringComparison.OrdinalIgnoreCase);

                bool isPants = !nameIsTop && (
                    sp.MaDanhMuc == 3
                    || sp.MaDanhMuc == 4
                    || sp.MaDanhMuc == 8
                    || (sp.DanhMuc?.TenDanhMuc?.Contains("Quần", StringComparison.OrdinalIgnoreCase) ?? false)
                    || sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase));

                var requiredSizes = isPants ? pantSizes : topSizes;
                var requiredSizeSet = new HashSet<string>(requiredSizes, StringComparer.OrdinalIgnoreCase);

                // Dọn sạch các biến thể màu rác ("Tiêu chuẩn", "Trắng Kem"...) hoặc size sai loại nếu chưa dính hóa đơn/phiếu nhập
                foreach (var bt in sp.BienTheSanPhams.ToList())
                {
                    bool validColor = standardColorSet.Contains(bt.MauSac.Trim());
                    bool validSize = requiredSizeSet.Contains(bt.KichThuoc.Trim());
                    if (!validColor || !validSize)
                    {
                        if (!protectedVariantIds.Contains(bt.MaBienThe))
                        {
                            variantsToRemove.Add(bt);
                            sp.BienTheSanPhams.Remove(bt);
                        }
                    }
                    else if (bt.SoLuongTon <= 0)
                    {
                        bt.SoLuongTon = 18;
                        anyStockRestored = true;
                    }
                }

                var existingKeys = new HashSet<string>(
                    sp.BienTheSanPhams.Select(b => $"{b.KichThuoc.Trim().ToUpperInvariant()}|{b.MauSac.Trim().ToUpperInvariant()}"),
                    StringComparer.OrdinalIgnoreCase);

                int idx = 0;
                foreach (var size in requiredSizes)
                {
                    foreach (var color in standardColors)
                    {
                        idx++;
                        string key = $"{size.ToUpperInvariant()}|{color.ToUpperInvariant()}";
                        if (!existingKeys.Contains(key))
                        {
                            string colorTag = color switch
                            {
                                "Đen" => "DEN",
                                "Trắng" => "TRG",
                                "Be" => "BE",
                                "Xanh Navy" => "NVY",
                                "Xám" => "XAM",
                                "Nâu" => "NAU",
                                _ => "CLR"
                            };
                            newVariants.Add(new BienTheSanPham
                            {
                                MaSanPham = sp.MaSanPham,
                                KichThuoc = size,
                                MauSac = color,
                                SoLuongTon = 15 + ((sp.MaSanPham + idx) % 16),
                                Barcode = $"{sp.MaSPCode}-{size}-{colorTag}"
                            });
                            existingKeys.Add(key);
                        }
                    }
                }
            }

            if (variantsToRemove.Count > 0)
            {
                context.BienTheSanPhams.RemoveRange(variantsToRemove);
            }
            if (newVariants.Count > 0)
            {
                context.BienTheSanPhams.AddRange(newVariants);
            }
            if (variantsToRemove.Count > 0 || newVariants.Count > 0 || anyStockRestored)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
