using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace QuanLyCuaHangQuanAo.Utils
{
    /// <summary>
    /// BÀI 4 - LAB 5: Tiện ích xử lý Mật khẩu dùng một lần (OTP - One-Time Password)
    /// </summary>
    public static class OtpUtil
    {
        // Bộ nhớ tạm lưu trữ mã OTP trong bộ nhớ ứng dụng
        // Key: Email, Value: (Mã OTP, Thời gian hết hạn)
        private static readonly ConcurrentDictionary<string, (string OtpCode, DateTime ExpireTime)> OtpStore 
            = new ConcurrentDictionary<string, (string OtpCode, DateTime ExpireTime)>();

        // Thời gian hiệu lực của mã OTP: 5 phút
        public const int OTP_EXPIRY_MINUTES = 5;

        /// <summary>
        /// Sinh mã OTP gồm 6 chữ số ngẫu nhiên an toàn (000000 - 999999)
        /// </summary>
        public static string GenerateOtp(string email)
        {
            // Sử dụng RandomNumberGenerator an toàn mật mã học
            int number = RandomNumberGenerator.GetInt32(100000, 1000000);
            string otp = number.ToString();

            DateTime expireTime = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);
            OtpStore[email.Trim().ToLowerInvariant()] = (otp, expireTime);

            return otp;
        }

        /// <summary>
        /// Xác thực mã OTP người dùng nhập vào
        /// </summary>
        /// <param name="email">Email cần xác thực</param>
        /// <param name="inputOtp">Mã OTP người dùng nhập</param>
        /// <param name="errorMessage">Thông báo lỗi chi tiết</param>
        /// <returns>True nếu mã OTP chính xác và còn hạn</returns>
        public static bool ValidateOtp(string email, string inputOtp, out string errorMessage)
        {
            errorMessage = string.Empty;
            string key = email.Trim().ToLowerInvariant();

            if (!OtpStore.TryGetValue(key, out var record))
            {
                errorMessage = "Không tìm thấy yêu cầu mã OTP nào cho email này hoặc mã đã bị hủy.";
                return false;
            }

            if (DateTime.UtcNow > record.ExpireTime)
            {
                OtpStore.TryRemove(key, out _);
                errorMessage = "Mã OTP đã hết hiệu lực (quá 5 phút). Vui lòng yêu cầu mã mới.";
                return false;
            }

            if (record.OtpCode != inputOtp.Trim())
            {
                errorMessage = "Mã OTP không chính xác. Vui lòng kiểm tra lại.";
                return false;
            }

            // Xác thực thành công: xóa OTP để đảm bảo đúng tính chất "dùng một lần" (One-Time)
            OtpStore.TryRemove(key, out _);
            return true;
        }

        /// <summary>
        /// Hủy bỏ OTP của email
        /// </summary>
        public static void ClearOtp(string email)
        {
            OtpStore.TryRemove(email.Trim().ToLowerInvariant(), out _);
        }
    }
}
