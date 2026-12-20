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
            }
        };

        public static async Task EnsureMinimum20PerCategoryAsync(QLCuaHangQuanAoDbContext context, string? webRootPath = null)
        {
            var categories = await context.DanhMucs.OrderBy(c => c.MaDanhMuc).ToListAsync();
            var brands = await context.ThuongHieus.OrderBy(b => b.MaThuongHieu).ToListAsync();
            if (!categories.Any() || !brands.Any()) return;

            // 1. Đảm bảo có sẵn Vai trò KhachHang và tài khoản mẫu khach_nam
            var roleKh = await context.VaiTros.FirstOrDefaultAsync(v => v.TenVaiTro == "KhachHang");
            if (roleKh == null)
            {
                roleKh = new VaiTro
                {
                    TenVaiTro = "KhachHang",
                    MoTa = "Khách hàng thành viên mua sắm trực tuyến"
                };
                context.VaiTros.Add(roleKh);
                await context.SaveChangesAsync();
            }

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
                    ("Áo Sơ Mi Linen Kem Dáng Rộng Unisex", 205000m, 379000m, "Sợi Linen thân thiện làn da, bảng màu trung tính chuẩn Hàn Quốc.")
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
                    ("Áo Thun Supima Cotton Cao Cấp Mềm Mượt", 155000m, 295000m, "Sợi bông Supima dài gấp rưỡi thông thường, bền màu sau 50 lần giặt.")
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
                    ("Quần Jean Unisex Dáng Thụng Retro 90s", 305000m, 575000m, "Lấy cảm hứng cổ điển thập niên 90, chất vải bền bỉ cá tính.")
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
                    ("Quần Tây Nam Xanh Than Lịch Lãm Dự Tiệc", 285000m, 535000m, "Tông xanh navy sang trọng dễ kết hợp áo sơ mi trắng và giày tây.")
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
                    ("Đầm Hoa Nhí Cổ Vuông Tay Phồng Ngọt Ngào", 240000m, 459000m, "Tông màu trang nhã tôn da sáng, phom chuẩn từng đường kim mũi chỉ.")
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
                    ("Áo Khoác Nỉ Khóa Kéo Cổ Đứng Tối Giản", 215000m, 399000m, "Không mũ gọn gàng lịch sự, dễ mặc đi học và đi làm hàng ngày.")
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
                    ("Áo Len Dệt Kim Mỏng Tay Dài Co Giãn", 205000m, 389000m, "Mềm nhẹ ôm vừa vặn cơ thể, không bai nhão sau thời gian dài sử dụng.")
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

            // 3. QUÉT KHỬ TRÙNG LẶP 100% TRÊN TOÀN BỘ 140 SẢN PHẨM (KỂ CẢ TRÙNG ĐƯỜNG DẪN HOẶC TRÙNG FILE BYTES TRÊN ĐĨA)
            var allProducts = await context.SanPhams.OrderBy(s => s.MaSanPham).ToListAsync();
            var usedImageKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var usedPhotoUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var catCursor = new Dictionary<int, int>();
            bool anyImageUpdated = false;

            foreach (var sp in allProducts)
            {
                string img = (sp.HinhAnh ?? "").Trim();
                string dedupeKey = img;

                // Nếu là file local trong wwwroot, tính luôn mã băm SHA256 của file để phát hiện 2 file khác tên nhưng trùng nội dung ảnh
                if (!string.IsNullOrEmpty(webRootPath) && img.StartsWith("/"))
                {
                    string diskPath = Path.Combine(webRootPath, img.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(diskPath))
                    {
                        try
                        {
                            using var stream = File.OpenRead(diskPath);
                            byte[] hash = SHA256.HashData(stream);
                            dedupeKey = "SHA256:" + Convert.ToHexString(hash);
                        }
                        catch { }
                    }
                    else
                    {
                        // File không tồn tại -> bắt buộc thay bằng ảnh thật
                        dedupeKey = "";
                    }
                }

                if (string.IsNullOrEmpty(dedupeKey) || !usedImageKeys.Add(dedupeKey))
                {
                    // Sản phẩm này bị trùng ảnh (hoặc thiếu ảnh) -> Cấp ngay 1 URL ảnh mới chưa từng dùng trong đúng danh mục
                    var pool = UniqueCategoryPhotoUrls.ContainsKey(sp.MaDanhMuc)
                        ? UniqueCategoryPhotoUrls[sp.MaDanhMuc]
                        : UniqueCategoryPhotoUrls[1];

                    int idx = catCursor.ContainsKey(sp.MaDanhMuc) ? catCursor[sp.MaDanhMuc] : 0;
                    string? replacement = null;

                    while (idx < pool.Length)
                    {
                        string candidate = pool[idx++];
                        if (!usedPhotoUrls.Contains(candidate) && !usedImageKeys.Contains(candidate))
                        {
                            replacement = candidate;
                            break;
                        }
                    }

                    // Nếu danh mục này cần vượt quá 12 ảnh mới, lấy từ kho dự phòng các danh mục khác chưa dùng
                    if (replacement == null)
                    {
                        foreach (var kv in UniqueCategoryPhotoUrls.Values)
                        {
                            foreach (var candidate in kv)
                            {
                                if (!usedPhotoUrls.Contains(candidate) && !usedImageKeys.Contains(candidate))
                                {
                                    replacement = candidate;
                                    break;
                                }
                            }
                            if (replacement != null) break;
                        }
                    }

                    catCursor[sp.MaDanhMuc] = idx;
                    if (replacement != null)
                    {
                        sp.HinhAnh = replacement;
                        usedPhotoUrls.Add(replacement);
                        usedImageKeys.Add(replacement);
                        anyImageUpdated = true;
                    }
                }
                else if (img.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    usedPhotoUrls.Add(img);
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

            // 5. Đảm bảo TOÀN BỘ sản phẩm đều có đủ Size (Áo: S, M, L, XL | Quần: 29, 30, 31, 32) và đủ 6 Màu sắc cơ bản
            string[] topSizes = new[] { "S", "M", "L", "XL" };
            string[] pantSizes = new[] { "29", "30", "31", "32" };
            string[] standardColors = new[] { "Đen", "Trắng", "Be", "Xanh Navy", "Xám", "Nâu" };

            var allProductsWithVariants = await context.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.BienTheSanPhams)
                .ToListAsync();

            var newVariants = new List<BienTheSanPham>();
            foreach (var sp in allProductsWithVariants)
            {
                bool isPants = sp.MaDanhMuc == 3
                    || sp.MaDanhMuc == 4
                    || (sp.DanhMuc?.TenDanhMuc?.Contains("Quần", StringComparison.OrdinalIgnoreCase) ?? false)
                    || sp.TenSanPham.Contains("Quần", StringComparison.OrdinalIgnoreCase);

                var requiredSizes = isPants ? pantSizes : topSizes;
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

            if (newVariants.Count > 0)
            {
                context.BienTheSanPhams.AddRange(newVariants);
                await context.SaveChangesAsync();
            }
        }
    }
}
