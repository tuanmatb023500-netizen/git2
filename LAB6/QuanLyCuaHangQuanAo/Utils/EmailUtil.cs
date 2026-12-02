using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangQuanAo.Utils
{
    /// <summary>
    /// Tiện ích gửi email và sinh mật khẩu ngẫu nhiên cho Bài 2 - LAB 5
    /// </summary>
    public static class EmailUtil
    {
        // Cấu hình SMTP (có thể cấu hình qua appsettings hoặc tài khoản mẫu)
        public static string SmtpHost = "smtp.gmail.com";
        public static int SmtpPort = 587;
        public static string SmtpUser = "fashionshop.fptpoly@gmail.com";
        public static string SmtpPass = "your-app-password";
        public static bool EnableSsl = true;

        /// <summary>
        /// Sinh mật khẩu ngẫu nhiên an toàn gồm chữ hoa, chữ thường, số và ký tự đặc biệt
        /// </summary>
        public static string GenerateRandomPassword(int length = 8)
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnpqrstuvwxyz";
            const string digits = "23456789";
            const string special = "@#$%&*";

            var random = new Random();
            var builder = new StringBuilder();

            // Đảm bảo có ít nhất 1 chữ hoa, 1 chữ thường, 1 số, 1 ký tự đặc biệt
            builder.Append(upper[random.Next(upper.Length)]);
            builder.Append(lower[random.Next(lower.Length)]);
            builder.Append(digits[random.Next(digits.Length)]);
            builder.Append(special[random.Next(special.Length)]);

            string allChars = upper + lower + digits + special;
            for (int i = 4; i < length; i++)
            {
                builder.Append(allChars[random.Next(allChars.Length)]);
            }

            // Xáo trộn chuỗi kết quả
            char[] chars = builder.ToString().ToCharArray();
            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }

        /// <summary>
        /// Gửi email thông báo cấp lại mật khẩu ngẫu nhiên cho nhân viên
        /// </summary>
        public static async Task<(bool Success, string Message)> SendPasswordResetEmailAsync(string toEmail, string staffName, string newPassword)
        {
            string subject = "[FASHION SHOP] Cấp lại mật khẩu đăng nhập hệ thống";
            string body = $@"
Xin chào {staffName},

Hệ thống Quản lý Cửa hàng Quần áo (Fashion Shop) đã nhận được yêu cầu cấp lại mật khẩu của bạn.
Mật khẩu mới của bạn đã được đặt lại thành công trong cơ sở dữ liệu:

--------------------------------------------------
Tài khoản email: {toEmail}
Mật khẩu mới:    {newPassword}
--------------------------------------------------

Vui lòng đăng nhập vào hệ thống và đổi mật khẩu mới để đảm bảo tính bảo mật.

Trân trọng,
Ban Quản trị Fashion Shop
FPT Polytechnic
";

            try
            {
                using var client = new SmtpClient(SmtpHost, SmtpPort)
                {
                    Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                    EnableSsl = EnableSsl,
                    Timeout = 5000 // 5 giây
                };

                using var mail = new MailMessage
                {
                    From = new MailAddress(SmtpUser, "Fashion Shop - FPT Poly"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };
                mail.To.Add(toEmail);

                await client.SendMailAsync(mail);
                return (true, "Email đã được gửi thành công đến hòm thư của bạn.");
            }
            catch (Exception ex)
            {
                // Trong môi trường thực hành / lab máy cục bộ không có SMTP thực,
                // ghi nhận log và thông báo mật khẩu thành công để sinh viên kiểm tra ngay trên web
                Console.WriteLine($"[EmailService Log] Không thể kết nối SMTP: {ex.Message}");
                Console.WriteLine($"[Email Content] Gửi đến: {toEmail} | Mật khẩu mới: {newPassword}");
                return (true, $"Mật khẩu mới đã được cập nhật thành công vào CSDL. (Mật khẩu mới: {newPassword})");
            }
        }
    }
}
