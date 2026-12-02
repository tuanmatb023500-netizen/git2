using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.DAL;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.Controllers
{
    /// <summary>
    /// BÀI 1 & BÀI 2 - LAB 5: Controller Quản lý nhân viên cửa hàng (Chỉ dành cho Quản lý - ManagerOnly)
    /// </summary>
    [Authorize(Policy = "ManagerOnly")]
    public class UsersController : Controller
    {
        // GET: /Users
        public IActionResult Index()
        {
            ViewData["Title"] = "Quản lý nhân viên";
            var users = UserDAL.GetAll();
            return View(users);
        }

        // GET: /Users/Details/5
        public IActionResult Details(int id)
        {
            var user = UserDAL.GetById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["Title"] = $"Chi tiết nhân viên: {user.FullName}";
            return View(user);
        }

        // GET: /Users/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "Thêm mới nhân viên";
            return View(new UserDAL { Active = true, Role = false });
        }

        // POST: /Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserDAL user)
        {
            if (string.IsNullOrWhiteSpace(user.FullName))
                ModelState.AddModelError("FullName", "Vui lòng nhập họ và tên nhân viên.");
            if (string.IsNullOrWhiteSpace(user.Email))
                ModelState.AddModelError("Email", "Vui lòng nhập địa chỉ email.");
            if (string.IsNullOrWhiteSpace(user.Password))
                ModelState.AddModelError("Password", "Vui lòng nhập mật khẩu khởi tạo.");

            // Kiểm tra trùng email
            var existing = UserDAL.GetByEmail(user.Email);
            if (existing != null)
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng cho một tài khoản khác.");
            }

            if (ModelState.IsValid)
            {
                int newId = UserDAL.Insert(user);
                if (newId > 0)
                {
                    TempData["Success"] = $"Thêm nhân viên \"{user.FullName}\" ({user.Email}) thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Thêm nhân viên thất bại. Vui lòng thử lại.");
            }

            return View(user);
        }

        // GET: /Users/Edit/5
        public IActionResult Edit(int id)
        {
            var user = UserDAL.GetById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = $"Chỉnh sửa nhân viên: {user.FullName}";
            return View(user);
        }

        // POST: /Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UserDAL user)
        {
            if (id != user.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(user.FullName))
                ModelState.AddModelError("FullName", "Họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(user.Email))
                ModelState.AddModelError("Email", "Email không được để trống.");

            if (ModelState.IsValid)
            {
                // Nếu không nhập mật khẩu mới, giữ nguyên mật khẩu cũ
                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    var oldUser = UserDAL.GetById(id);
                    user.Password = oldUser?.Password ?? "123456";
                }

                bool success = UserDAL.Update(user);
                if (success)
                {
                    TempData["Success"] = $"Cập nhật thông tin nhân viên \"{user.FullName}\" thành công!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cập nhật không thành công.");
            }

            return View(user);
        }

        // GET: /Users/Delete/5
        public IActionResult Delete(int id)
        {
            var user = UserDAL.GetById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên!";
                return RedirectToAction(nameof(Index));
            }

            // Không cho phép tự xóa tài khoản của chính mình
            string? currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserIdStr, out int currentUserId) && currentUserId == id)
            {
                TempData["Error"] = "Bạn không thể tự xóa tài khoản đang đăng nhập của chính mình!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = $"Xác nhận xóa nhân viên: {user.FullName}";
            return View(user);
        }

        // POST: /Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = UserDAL.GetById(id);
            if (user == null)
            {
                TempData["Error"] = "Nhân viên không tồn tại!";
                return RedirectToAction(nameof(Index));
            }

            bool success = UserDAL.Delete(id);
            if (success)
            {
                TempData["Success"] = $"Đã xóa tài khoản nhân viên \"{user.FullName}\" thành công!";
            }
            else
            {
                TempData["Error"] = "Xóa thất bại. Nhân viên này có thể đang liên kết với các hóa đơn đã lập.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Users/ResetPasswordDirect/5 (BÀI 2: Cấp lại mật khẩu trực tiếp từ phía Quản lý)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPasswordDirect(int id)
        {
            var user = UserDAL.GetById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên!";
                return RedirectToAction(nameof(Index));
            }

            // Sinh mật khẩu ngẫu nhiên an toàn
            string newPassword = EmailUtil.GenerateRandomPassword(8);

            // Cập nhật CSDL
            bool updated = UserDAL.UpdatePassword(id, newPassword);
            if (updated)
            {
                // Gửi email
                var (sent, msg) = await EmailUtil.SendPasswordResetEmailAsync(user.Email, user.FullName, newPassword);
                TempData["Success"] = $"Đã đặt lại mật khẩu ngẫu nhiên cho nhân viên {user.FullName}. Mật khẩu mới: {newPassword}";
            }
            else
            {
                TempData["Error"] = "Cấp lại mật khẩu thất bại!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
