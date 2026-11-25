using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;
using Xunit;

namespace QLCuaHangQuanAo.Tests
{
    public class QuanLyCuaHangTests
    {
        private QLCuaHangQuanAoDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<QLCuaHangQuanAoDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var context = new QLCuaHangQuanAoDbContext(options);
            SeedTestData(context);
            return context;
        }

        private void SeedTestData(QLCuaHangQuanAoDbContext context)
        {
            if (!context.VaiTros.Any())
            {
                var roleAdmin = new VaiTro { MaVaiTro = 1, TenVaiTro = "Admin", MoTa = "Quản trị" };
                var roleStaff = new VaiTro { MaVaiTro = 2, TenVaiTro = "NhanVien", MoTa = "Bán hàng" };
                context.VaiTros.AddRange(roleAdmin, roleStaff);

                var userAdmin = new NguoiDung
                {
                    MaNguoiDung = 1,
                    TenDangNhap = "admin",
                    MatKhau = "admin123",
                    HoTen = "Admin Tester",
                    MaVaiTro = 1,
                    TrangThai = true
                };
                context.NguoiDungs.Add(userAdmin);

                var category = new DanhMuc { MaDanhMuc = 1, TenDanhMuc = "Áo Sơ Mi Nam", TrangThai = true };
                var brand = new ThuongHieu { MaThuongHieu = 1, TenThuongHieu = "Coolmate", XuatXu = "Việt Nam" };
                context.DanhMucs.Add(category);
                context.ThuongHieus.Add(brand);

                var product = new SanPham
                {
                    MaSanPham = 1,
                    MaSPCode = "SPTEST01",
                    TenSanPham = "Áo sơ mi trắng Oxford",
                    MaDanhMuc = 1,
                    MaThuongHieu = 1,
                    GiaNhap = 100000,
                    GiaBan = 200000,
                    TrangThai = true
                };
                context.SanPhams.Add(product);

                var variant1 = new BienTheSanPham
                {
                    MaBienThe = 1,
                    MaSanPham = 1,
                    KichThuoc = "M",
                    MauSac = "Trắng",
                    SoLuongTon = 10,
                    Barcode = "893001"
                };
                var variant2 = new BienTheSanPham
                {
                    MaBienThe = 2,
                    MaSanPham = 1,
                    KichThuoc = "L",
                    MauSac = "Trắng",
                    SoLuongTon = 5,
                    Barcode = "893002"
                };
                context.BienTheSanPhams.AddRange(variant1, variant2);

                var customer = new KhachHang
                {
                    MaKhachHang = 1,
                    HoTen = "Khách Hàng Test",
                    SoDienThoai = "0988000111",
                    DiemTichLuy = 10
                };
                context.KhachHangs.Add(customer);

                context.SaveChanges();
            }
        }

        [Fact]
        public async Task Test_DangNhap_ThanhCong_Va_ThatBai()
        {
            // Arrange
            using var context = GetInMemoryDbContext(Guid.NewGuid().ToString());
            var dal = new NguoiDungDAL(context);

            // Act - Đăng nhập đúng
            var userSuccess = await dal.DangNhapAsync("admin", "admin123");
            // Act - Đăng nhập sai pass
            var userFail = await dal.DangNhapAsync("admin", "sai_mat_khau");

            // Assert
            Assert.NotNull(userSuccess);
            Assert.Equal("admin", userSuccess.TenDangNhap);
            Assert.Equal("Admin Tester", userSuccess.HoTen);
            Assert.Null(userFail);
        }

        [Fact]
        public void Test_TinhToanTienGioHang_Va_GiamGia()
        {
            // Arrange
            var items = new List<CartItemViewModel>
            {
                new CartItemViewModel { MaBienThe = 1, DonGia = 200000, SoLuong = 2 }, // 400.000
                new CartItemViewModel { MaBienThe = 2, DonGia = 300000, SoLuong = 1 }  // 300.000
            };
            decimal discount = 50000;

            // Act
            decimal subTotal = items.Sum(x => x.ThanhTien);
            decimal finalTotal = subTotal - discount;

            // Assert
            Assert.Equal(700000, subTotal);
            Assert.Equal(650000, finalTotal);
        }

        [Fact]
        public async Task Test_BanHang_TruTonKho_ThanhCong()
        {
            // Arrange
            using var context = GetInMemoryDbContext(Guid.NewGuid().ToString());
            var dal = new BanHangDAL(context);

            var cartItems = new List<CartItemViewModel>
            {
                new CartItemViewModel
                {
                    MaBienThe = 1,
                    TenSanPham = "Áo sơ mi trắng Oxford",
                    KichThuoc = "M",
                    MauSac = "Trắng",
                    DonGia = 200000,
                    SoLuong = 3,
                    SoLuongTon = 10
                }
            };

            // Act
            var result = await dal.TaoHoaDonAsync(
                maNguoiDung: 1,
                maKhachHang: 1,
                giamGia: 0,
                phuongThucThanhToan: "Tiền mặt",
                ghiChu: "Test bán hàng",
                cartItems: cartItems);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Invoice);
            Assert.Equal(600000, result.Invoice.TongThanhToan);

            // Kiểm tra tồn kho đã bị trừ từ 10 xuống 7
            var updatedVariant = await context.BienTheSanPhams.FindAsync(1);
            Assert.NotNull(updatedVariant);
            Assert.Equal(7, updatedVariant.SoLuongTon);
        }

        [Fact]
        public async Task Test_BanHang_VuotQuaTonKho_BaoLoi()
        {
            // Arrange
            using var context = GetInMemoryDbContext(Guid.NewGuid().ToString());
            var dal = new BanHangDAL(context);

            // Biến thể 2 chỉ có tồn kho là 5 cái, khách muốn mua 10 cái
            var cartItems = new List<CartItemViewModel>
            {
                new CartItemViewModel
                {
                    MaBienThe = 2,
                    TenSanPham = "Áo sơ mi trắng",
                    KichThuoc = "L",
                    MauSac = "Trắng",
                    DonGia = 200000,
                    SoLuong = 10,
                    SoLuongTon = 5
                }
            };

            // Act
            var result = await dal.TaoHoaDonAsync(
                maNguoiDung: 1,
                maKhachHang: 1,
                giamGia: 0,
                phuongThucThanhToan: "Tiền mặt",
                ghiChu: "Test vượt tồn kho",
                cartItems: cartItems);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("không đủ số lượng", result.Message);

            // Tồn kho không bị trừ
            var variant = await context.BienTheSanPhams.FindAsync(2);
            Assert.NotNull(variant);
            Assert.Equal(5, variant.SoLuongTon);
        }

        [Fact]
        public async Task Test_ThemDanhMuc_Va_ThuongHieu()
        {
            // Arrange
            using var context = GetInMemoryDbContext(Guid.NewGuid().ToString());
            var dal = new DanhMucDAL(context);

            var newCategory = new DanhMuc { TenDanhMuc = "Quần Kaki", MoTa = "Quần kaki công sở nam" };
            var newBrand = new ThuongHieu { TenThuongHieu = "Uniqlo Japan", XuatXu = "Nhật Bản" };

            // Act
            var addCatResult = await dal.ThemDanhMucAsync(newCategory);
            var addBrandResult = await dal.ThemThuongHieuAsync(newBrand);
            var allCats = await dal.LayTatCaDanhMucAsync();
            var allBrands = await dal.LayTatCaThuongHieuAsync();

            // Assert
            Assert.True(addCatResult);
            Assert.True(addBrandResult);
            Assert.Contains(allCats, c => c.TenDanhMuc == "Quần Kaki");
            Assert.Contains(allBrands, b => b.TenThuongHieu == "Uniqlo Japan");
        }
    }
}
