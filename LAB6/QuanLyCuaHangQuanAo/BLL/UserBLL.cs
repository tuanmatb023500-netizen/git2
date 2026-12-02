using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Người dùng (nhân viên / quản lý)
    /// </summary>
    public class UserBLL
    {
        // Hằng số phân quyền
        public const bool ROLE_STAFF = false;    // Nhân viên
        public const bool ROLE_MANAGER = true;   // Quản lý

        /// <summary>
        /// Đăng nhập hệ thống
        /// </summary>
        /// <returns>Đối tượng UserDAL nếu đăng nhập thành công, null nếu thất bại</returns>
        public static UserDAL Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email không được để trống.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Mật khẩu không được để trống.");

            UserDAL user = UserDAL.Login(email.Trim(), password);
            if (user == null)
                throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng, hoặc tài khoản đã bị vô hiệu hóa.");

            return user;
        }

        /// <summary>
        /// Lấy tất cả người dùng
        /// </summary>
        public static List<UserDAL> GetAll()
        {
            return UserDAL.GetAll();
        }

        /// <summary>
        /// Lấy người dùng theo ID
        /// </summary>
        public static UserDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return UserDAL.GetById(id);
        }

        /// <summary>
        /// Thêm người dùng mới
        /// </summary>
        public static bool Insert(UserDAL entity)
        {
            ValidateUser(entity);
            int newId = UserDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Cập nhật thông tin người dùng
        /// </summary>
        public static bool Update(UserDAL entity)
        {
            if (entity.Id <= 0) throw new ArgumentException("ID không hợp lệ.");
            ValidateUser(entity);
            return UserDAL.Update(entity);
        }

        /// <summary>
        /// Đổi trạng thái hoạt động / vô hiệu hóa
        /// </summary>
        public static bool ToggleActive(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            UserDAL user = UserDAL.GetById(id);
            if (user == null) throw new InvalidOperationException("Không tìm thấy người dùng.");
            user.Active = !user.Active;
            return UserDAL.Update(user);
        }

        /// <summary>
        /// Xóa người dùng
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return UserDAL.Delete(id);
        }

        private static void ValidateUser(UserDAL entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Email))
                throw new ArgumentException("Email không được để trống.");
            if (!entity.Email.Contains("@"))
                throw new ArgumentException("Email không đúng định dạng.");
            if (string.IsNullOrWhiteSpace(entity.Password))
                throw new ArgumentException("Mật khẩu không được để trống.");
            if (entity.Password.Length < 6)
                throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự.");
            if (string.IsNullOrWhiteSpace(entity.FullName))
                throw new ArgumentException("Họ tên không được để trống.");
        }
    }
}
