using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class UserDAL
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool Role { get; set; } // 0 = Nhân viên, 1 = Quản lý
        public bool Active { get; set; } = true;

        public UserDAL() { }

        public UserDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            Email = row["email"] != DBNull.Value ? row["email"].ToString()! : "";
            Password = row["password"] != DBNull.Value ? row["password"].ToString()! : "";
            FullName = row["full_name"] != DBNull.Value ? row["full_name"].ToString()! : "";
            Phone = row["phone"] != DBNull.Value ? row["phone"].ToString()! : "";
            Role = row["role"] != DBNull.Value && Convert.ToBoolean(row["role"]);
            Active = row["active"] != DBNull.Value && Convert.ToBoolean(row["active"]);
        }

        public static List<UserDAL> GetAll()
        {
            List<UserDAL> list = new List<UserDAL>();
            string sql = "SELECT * FROM users ORDER BY id DESC";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UserDAL(row));
            }
            return list;
        }

        public static UserDAL? GetById(int id)
        {
            string sql = "SELECT * FROM users WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new UserDAL(dt.Rows[0]);
            }
            return null;
        }

        public static UserDAL? GetByEmail(string email)
        {
            string sql = "SELECT * FROM users WHERE email = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { email.Trim() });
            if (dt.Rows.Count > 0)
            {
                return new UserDAL(dt.Rows[0]);
            }
            return null;
        }

        public static UserDAL? Login(string email, string password)
        {
            string sql = "SELECT * FROM users WHERE email = @1 AND password = @2 AND active = 1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { email.Trim(), password });
            if (dt.Rows.Count > 0)
            {
                return new UserDAL(dt.Rows[0]);
            }
            return null;
        }

        public static UserDAL? Authenticate(string email, string password)
        {
            return Login(email, password);
        }

        public UserDAL? AuthenticateUser(string email, string password)
        {
            return Login(email, password);
        }

        /// <summary>
        /// BÀI 2 - LAB 5: Đặt lại mật khẩu ngẫu nhiên cho nhân viên trong CSDL
        /// </summary>
        public static bool UpdatePassword(int id, string newPassword)
        {
            string sql = "UPDATE users SET password = @1 WHERE id = @2";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { newPassword, id });
            return rows > 0;
        }

        /// <summary>
        /// BÀI 2 - LAB 5: Đặt lại mật khẩu theo email nhân viên
        /// </summary>
        public static bool ResetPasswordByEmail(string email, string newPassword)
        {
            string sql = "UPDATE users SET password = @1 WHERE email = @2";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { newPassword, email.Trim() });
            return rows > 0;
        }

        public static int Insert(UserDAL entity)
        {
            string sql = @"INSERT INTO users (email, password, full_name, phone, role, active) 
                           VALUES (@1, @2, @3, @4, @5, @6); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.Email.Trim(),
                entity.Password,
                entity.FullName.Trim(),
                (object)entity.Phone ?? DBNull.Value,
                entity.Role,
                entity.Active
            });
            return Convert.ToInt32(result);
        }

        public static bool Update(UserDAL entity)
        {
            string sql = @"UPDATE users 
                           SET email = @1, password = @2, full_name = @3, phone = @4, role = @5, active = @6 
                           WHERE id = @7";
            int rows = DBUtil.executeNonQuery(sql, new List<object> {
                entity.Email.Trim(),
                entity.Password,
                entity.FullName.Trim(),
                (object)entity.Phone ?? DBNull.Value,
                entity.Role,
                entity.Active,
                entity.Id
            });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM users WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }

        // Instance methods for DI
        public List<UserDAL> GetAllUsers() => GetAll();
        public UserDAL? GetUserById(int id) => GetById(id);
    }
}
