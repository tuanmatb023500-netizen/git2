using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLCuaHangQuanAo.DAL;
using QLCuaHangQuanAo.Models;

namespace QLCuaHangQuanAo.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly NguoiDungDAL _nguoiDungDAL;
        private readonly KhachHangDAL _khachHangDAL;

        public AuthController(NguoiDungDAL nguoiDungDAL, KhachHangDAL khachHangDAL)
        {
            _nguoiDungDAL = nguoiDungDAL;
            _khachHangDAL = khachHangDAL;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("KhachHang")) return RedirectToAction("Index", "Shop");
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Shop");
            }
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, message, user) = await _nguoiDungDAL.DangKyKhachHangAsync(
                model.TenDangNhap,
                model.MatKhau,
                model.HoTen,
                model.SoDienThoai,
                model.Email,
                model.DiaChi);

            if (!success || user == null)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim("Username", user.TenDangNhap),
                new Claim(ClaimTypes.Role, "KhachHang"),
                new Claim("MaKhachHang", (user.MaKhachHang ?? 0).ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

            TempData["Success"] = "Chào mừng bạn đến với ShopViet! Tài khoản đã sẵn sàng mua sắm.";
            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _nguoiDungDAL.DangNhapAsync(model.TenDangNhap, model.MatKhau);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác hoặc tài khoản đã bị khóa!");
                return View(model);
            }

            string roleName = user.VaiTro?.TenVaiTro ?? "NhanVien";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim("Username", user.TenDangNhap),
                new Claim(ClaimTypes.Role, roleName),
                new Claim("MaKhachHang", (user.MaKhachHang ?? 0).ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.GhiNho,
                ExpiresUtc = model.GhiNho ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (roleName == "KhachHang")
            {
                return RedirectToAction("Index", "Shop");
            }
            if (roleName == "NhanVien")
            {
                return RedirectToAction("Index", "BanHang");
            }
            else if (roleName == "QuanLyKho")
            {
                return RedirectToAction("Index", "SanPham");
            }

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi)
        {
            string? userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login");
            }

            var success = await _nguoiDungDAL.DoiMatKhauAsync(userId, matKhauCu, matKhauMoi);
            if (success)
            {
                TempData["Success"] = "Đổi mật khẩu tài khoản thành công!";
            }
            else
            {
                TempData["Error"] = "Mật khẩu hiện tại không chính xác!";
            }

            string referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer)) return Redirect(referer);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("SHOPVIET_ONLINE_CART");
            HttpContext.Session.Remove("SHOPVIET_SELECTED_IDS");
            await HttpContext.Session.CommitAsync();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Shop");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
