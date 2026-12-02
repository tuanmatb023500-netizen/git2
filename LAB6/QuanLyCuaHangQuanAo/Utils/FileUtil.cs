using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QuanLyCuaHangQuanAo.Utils
{
    /// <summary>
    /// Tiện ích xử lý tập tin (upload, validate, xóa ảnh) theo yêu cầu LAB 4 - Dự án .NET 1
    /// </summary>
    public static class FileUtil
    {
        // Các đuôi file ảnh hợp lệ
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        
        // Dung lượng file tối đa: 5MB
        private const long MaxFileSizeInBytes = 5 * 1024 * 1024;

        /// <summary>
        /// Kiểm tra tập tin có phải là ảnh hợp lệ không
        /// </summary>
        public static bool IsValidImage(IFormFile? file, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (file == null || file.Length == 0)
            {
                errorMessage = "Vui lòng chọn tập tin tải lên.";
                return false;
            }

            if (file.Length > MaxFileSizeInBytes)
            {
                errorMessage = "Dung lượng ảnh vượt quá giới hạn cho phép (tối đa 5MB).";
                return false;
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
            {
                errorMessage = $"Định dạng tập tin không hợp lệ. Chỉ chấp nhận: {string.Join(", ", AllowedImageExtensions)}";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Lưu file tải lên vào thư mục chỉ định trong wwwroot và trả về đường dẫn tương đối
        /// </summary>
        /// <param name="file">Tập tin tải lên từ form</param>
        /// <param name="webRootPath">Đường dẫn wwwroot của ứng dụng</param>
        /// <param name="subFolder">Thư mục con (ví dụ: "uploads/products")</param>
        /// <returns>Đường dẫn tương đối của file (ví dụ: "/uploads/products/xyz.jpg")</returns>
        public static async Task<string> SaveFileAsync(IFormFile file, string webRootPath, string subFolder = "uploads")
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            string targetFolder = Path.Combine(webRootPath, subFolder.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string uniqueFileName = $"{Guid.NewGuid():N}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
            string physicalPath = Path.Combine(targetFolder, uniqueFileName);

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string normalizedSubFolder = subFolder.Trim('/').Replace('\\', '/');
            return $"/{normalizedSubFolder}/{uniqueFileName}";
        }

        /// <summary>
        /// Xóa file khỏi hệ thống lưu trữ wwwroot
        /// </summary>
        public static bool DeleteFile(string? relativePath, string webRootPath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return false;

            try
            {
                string cleanPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string physicalPath = Path.Combine(webRootPath, cleanPath);

                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xóa file ({relativePath}): {ex.Message}");
            }

            return false;
        }
    }
}
