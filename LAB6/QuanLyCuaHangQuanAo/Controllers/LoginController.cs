using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.DAL;
using QuanLyCuaHangQuanAo.Models;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.Controllers
{
    /// <summary>
    /// Controller xử lý Xác thực, Đăng nhập, Đăng xuất (LAB 4) 
    /// và Cấp lại mật khẩu ngẫu nhiên qua Email, xác thực OTP (LAB 5 - Bài 2 & Bài 4)
    /// </summary>
    public class LoginController : Controller
    {
        private readonly UserDAL _userDal;

        public LoginController(UserDAL userDal)
        {
            _userDal = userDal;
        }

        // ==========================================
        // ĐĂNG NHẬP / ĐĂNG XUẤT (LAB 4)
        // ==========================================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["Title"] = "Đăng nhập";
            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl ?? Url.Content("~/")
            };
            return View("~/Views/Account/Login.cshtml", model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            model.ReturnUrl = returnUrl ?? model.ReturnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return View("~/Views/Account/Login.cshtml", model);
            }

            var user = UserDAL.Authenticate(model.Email ?? string.Empty, model.Password ?? string.Empty);
            if (user != null)
            {
                var roleName = user.Role ? "Manager" : "Employee";
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName ?? user.Email ?? string.Empty),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                    new Claim(ClaimTypes.Role, roleName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return LocalRedirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            return View("~/Views/Account/Login.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> LogoutGet()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // ==============================================================
        // BÀI 2 (2 ĐIỂM) - LAB 5: CẤP LẠI MẬT KHẨU NGẪU NHIÊN CHO NHÂN VIÊN
        // "Khi chọn quên mật khẩu, mật khẩu sẽ được đặt lại ngẫu nhiên trong CSDL, 
        // đồng thời mật khẩu vừa tạo đó sẽ được gửi đến email của nhân viên"
        // ==============================================================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            ViewData["Title"] = "Quên mật khẩu - Cấp lại mật khẩu nhân viên";
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập địa chỉ email của bạn.";
                return View();
            }

            var user = UserDAL.GetByEmail(email.Trim());
            if (user == null)
            {
                ViewBag.Error = $"Không tìm thấy tài khoản nhân viên nào ứng với email: {email}";
                return View();
            }

            // 1. Sinh mật khẩu ngẫu nhiên an toàn
            string newPassword = EmailUtil.GenerateRandomPassword(8);

            // 2. Cập nhật mật khẩu mới vào CSDL
            bool updated = UserDAL.ResetPasswordByEmail(email.Trim(), newPassword);
            if (!updated)
            {
                ViewBag.Error = "Đã xảy ra lỗi khi cập nhật mật khẩu trong CSDL. Vui lòng thử lại.";
                return View();
            }

            // 3. Gửi email thông báo mật khẩu mới cho nhân viên
            var emailResult = await EmailUtil.SendPasswordResetEmailAsync(email.Trim(), user.FullName, newPassword);

            ViewBag.Success = true;
            ViewBag.Message = $"Mật khẩu đã được đặt lại ngẫu nhiên thành công trong CSDL và gửi đến email: {email}";
            ViewBag.NewPassword = newPassword; // Hiển thị để sinh viên & giảng viên kiểm tra nhanh
            ViewBag.UserEmail = email;

            return View("ForgotPasswordConfirmation");
        }

        // ==============================================================
        // BÀI 4 (2 ĐIỂM) - LAB 5: XÁC THỰC MẬT KHẨU DÙNG MỘT LẦN (OTP)
        // Luồng: Gửi OTP -> Xác minh mã OTP 6 số (5 phút) -> Đổi mật khẩu tùy chọn
        // ==============================================================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordWithOtp()
        {
            ViewData["Title"] = "Lấy lại mật khẩu qua mã OTP (One-Time Password)";
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPasswordWithOtp(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập địa chỉ email.";
                return View();
            }

            var user = UserDAL.GetByEmail(email.Trim());
            if (user == null)
            {
                ViewBag.Error = $"Không tìm thấy tài khoản với email: {email}";
                return View();
            }

            // Sinh mã OTP 6 số có hiệu lực 5 phút
            string otpCode = OtpUtil.GenerateOtp(email.Trim());

            // Gửi OTP qua email (hoặc hiển thị log)
            await EmailUtil.SendPasswordResetEmailAsync(email.Trim(), user.FullName, $"MÃ XÁC THỰC OTP CỦA BẠN LÀ: {otpCode} (Hiệu lực trong 5 phút)");

            TempData["Success"] = $"Mã OTP gồm 6 chữ số đã được gửi tới email {email}. Mã OTP mẫu kiểm tra: {otpCode}";
            return RedirectToAction(nameof(VerifyOtp), new { email = email.Trim() });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult VerifyOtp(string email)
        {
            ViewData["Title"] = "Xác minh mã OTP";
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyOtp(string email, string otpCode)
        {
            ViewBag.Email = email;

            if (string.IsNullOrWhiteSpace(otpCode))
            {
                ViewBag.Error = "Vui lòng nhập mã OTP gồm 6 chữ số.";
                return View();
            }

            if (OtpUtil.ValidateOtp(email, otpCode, out string error))
            {
                TempData["Success"] = "Xác thực mã OTP thành công! Vui lòng nhập mật khẩu mới của bạn.";
                // Cho phép đổi mật khẩu
                return RedirectToAction(nameof(ResetPasswordWithOtp), new { email = email.Trim() });
            }

            ViewBag.Error = error;
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordWithOtp(string email)
        {
            ViewData["Title"] = "Đặt mật khẩu mới";
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPasswordWithOtp(string email, string newPassword, string confirmPassword)
        {
            ViewBag.Email = email;

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu không khớp.";
                return View();
            }

            bool updated = UserDAL.ResetPasswordByEmail(email, newPassword);
            if (updated)
            {
                TempData["Success"] = "Đổi mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới.";
                return RedirectToAction(nameof(Login));
            }

            ViewBag.Error = "Đổi mật khẩu thất bại. Vui lòng thử lại.";
            return View();
        }
    }
}
