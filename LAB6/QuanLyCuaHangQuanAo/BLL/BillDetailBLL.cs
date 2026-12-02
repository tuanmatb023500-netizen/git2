using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Chi tiết hóa đơn
    /// </summary>
    public class BillDetailBLL
    {
        /// <summary>
        /// Lấy chi tiết hóa đơn theo ID hóa đơn
        /// </summary>
        public static List<BillDetailDAL> GetByBillId(int billId)
        {
            if (billId <= 0) throw new ArgumentException("ID hóa đơn không hợp lệ.");
            return BillDetailDAL.GetByBillId(billId);
        }

        /// <summary>
        /// Thêm dòng chi tiết hóa đơn
        /// </summary>
        public static bool Insert(int billId, int productDetailId, int quantity, decimal unitPrice)
        {
            if (billId <= 0) throw new ArgumentException("ID hóa đơn không hợp lệ.");
            if (productDetailId <= 0) throw new ArgumentException("ID biến thể sản phẩm không hợp lệ.");
            if (quantity <= 0) throw new ArgumentException("Số lượng phải > 0.");
            if (unitPrice <= 0) throw new ArgumentException("Đơn giá phải > 0.");

            BillDetailDAL entity = new BillDetailDAL
            {
                BillId = billId,
                ProductDetailId = productDetailId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalPrice = quantity * unitPrice
            };

            int newId = BillDetailDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Xóa dòng chi tiết hóa đơn
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return BillDetailDAL.Delete(id);
        }

        /// <summary>
        /// Tính tổng tiền từ danh sách chi tiết hóa đơn
        /// </summary>
        public static decimal CalculateTotal(List<BillDetailDAL> details)
        {
            if (details == null) return 0;
            decimal total = 0;
            foreach (BillDetailDAL d in details)
            {
                total += d.TotalPrice;
            }
            return total;
        }
    }
}
