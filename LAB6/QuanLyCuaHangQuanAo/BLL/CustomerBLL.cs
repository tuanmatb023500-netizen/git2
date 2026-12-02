using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Khách hàng thành viên
    /// </summary>
    public class CustomerBLL
    {
        // 1 điểm = 1.000 VNĐ (cứ 100.000 VNĐ được 100 điểm)
        private const decimal POINTS_PER_VND = 0.001m;
        // 100 điểm = 10.000 VNĐ giảm giá
        private const decimal VND_PER_POINT = 100m;

        /// <summary>
        /// Lấy tất cả khách hàng
        /// </summary>
        public static List<CustomerDAL> GetAll()
        {
            return CustomerDAL.GetAll();
        }

        /// <summary>
        /// Tìm khách hàng theo số điện thoại
        /// </summary>
        public static CustomerDAL GetByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Số điện thoại không được để trống.");
            return CustomerDAL.GetByPhone(phone.Trim());
        }

        /// <summary>
        /// Lấy khách hàng theo ID
        /// </summary>
        public static CustomerDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return CustomerDAL.GetById(id);
        }

        /// <summary>
        /// Đăng ký khách hàng thành viên mới
        /// </summary>
        public static bool Insert(string name, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Số điện thoại không được để trống.");
            if (!IsValidPhone(phone))
                throw new ArgumentException("Số điện thoại không đúng định dạng (10 chữ số, bắt đầu bằng 0).");

            // Kiểm tra số điện thoại đã tồn tại chưa
            CustomerDAL existing = CustomerDAL.GetByPhone(phone.Trim());
            if (existing != null)
                throw new InvalidOperationException("Số điện thoại này đã được đăng ký.");

            // Tạo mã khách hàng
            string code = GenerateCode();

            CustomerDAL entity = new CustomerDAL
            {
                Code = code,
                Name = name.Trim(),
                Phone = phone.Trim(),
                Points = 0,
                Active = true
            };

            int newId = CustomerDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public static bool Update(CustomerDAL entity)
        {
            if (entity.Id <= 0) throw new ArgumentException("ID không hợp lệ.");
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ArgumentException("Tên khách hàng không được để trống.");
            if (!IsValidPhone(entity.Phone))
                throw new ArgumentException("Số điện thoại không đúng định dạng.");
            return CustomerDAL.Update(entity);
        }

        /// <summary>
        /// Tích điểm cho khách hàng sau khi mua hàng
        /// </summary>
        /// <param name="customerId">ID khách hàng</param>
        /// <param name="totalAmount">Tổng tiền hóa đơn</param>
        public static int AccumulatePoints(int customerId, decimal totalAmount)
        {
            if (customerId <= 0) throw new ArgumentException("ID khách hàng không hợp lệ.");
            if (totalAmount <= 0) return 0;

            int pointsToAdd = (int)(totalAmount * POINTS_PER_VND);
            if (pointsToAdd > 0)
            {
                CustomerDAL.AddPoints(customerId, pointsToAdd);
            }
            return pointsToAdd;
        }

        /// <summary>
        /// Tính số tiền giảm giá từ điểm tích lũy
        /// </summary>
        public static decimal CalculateDiscount(int points)
        {
            if (points <= 0) return 0;
            return points * VND_PER_POINT;
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return CustomerDAL.Delete(id);
        }

        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            if (phone.Length != 10) return false;
            if (!phone.StartsWith("0")) return false;
            foreach (char c in phone)
                if (!char.IsDigit(c)) return false;
            return true;
        }

        private static string GenerateCode()
        {
            return "KH" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
