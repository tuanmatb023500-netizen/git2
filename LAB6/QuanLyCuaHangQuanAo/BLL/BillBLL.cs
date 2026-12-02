using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Hóa đơn bán hàng
    /// Xử lý nghiệp vụ: tạo hóa đơn, trừ tồn kho, tích điểm khách hàng
    /// </summary>
    public class BillBLL
    {
        /// <summary>
        /// Lấy tất cả hóa đơn
        /// </summary>
        public static List<BillDAL> GetAll()
        {
            return BillDAL.GetAll();
        }

        /// <summary>
        /// Lấy hóa đơn theo ID
        /// </summary>
        public static BillDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return BillDAL.GetById(id);
        }

        /// <summary>
        /// Tạo hóa đơn bán hàng mới.
        /// Quy trình: Kiểm tra tồn kho → Tạo hóa đơn → Tạo chi tiết → Trừ kho → Tích điểm
        /// </summary>
        /// <param name="userId">ID nhân viên bán hàng</param>
        /// <param name="customerId">ID khách hàng (null nếu khách lẻ)</param>
        /// <param name="items">Danh sách mặt hàng: (productDetailId, quantity, unitPrice)</param>
        /// <param name="discountAmount">Số tiền giảm giá từ điểm</param>
        /// <returns>ID hóa đơn vừa tạo, -1 nếu thất bại</returns>
        public static int CreateBill(int userId, int? customerId,
            List<(int ProductDetailId, int Quantity, decimal UnitPrice)> items,
            decimal discountAmount = 0)
        {
            if (userId <= 0) throw new ArgumentException("ID nhân viên không hợp lệ.");
            if (items == null || items.Count == 0)
                throw new ArgumentException("Hóa đơn phải có ít nhất một sản phẩm.");
            if (discountAmount < 0) throw new ArgumentException("Giảm giá không được âm.");

            // Bước 1: Kiểm tra tồn kho cho tất cả sản phẩm
            foreach (var item in items)
            {
                if (item.Quantity <= 0)
                    throw new ArgumentException($"Số lượng sản phẩm phải > 0.");
                if (item.UnitPrice <= 0)
                    throw new ArgumentException($"Đơn giá phải > 0.");

                ProductDetailDAL detail = ProductDetailDAL.GetById(item.ProductDetailId);
                if (detail == null)
                    throw new InvalidOperationException($"Không tìm thấy sản phẩm ID={item.ProductDetailId}.");
                if (detail.QuantityInStock < item.Quantity)
                    throw new InvalidOperationException(
                        $"Sản phẩm [{detail.Size}/{detail.Color}] không đủ hàng. Tồn kho: {detail.QuantityInStock}.");
            }

            // Bước 2: Tính tổng tiền
            decimal totalAmount = 0;
            foreach (var item in items)
            {
                totalAmount += item.Quantity * item.UnitPrice;
            }

            // Kiểm tra giảm giá không vượt tổng tiền
            if (discountAmount > totalAmount)
                throw new ArgumentException("Giảm giá không được lớn hơn tổng tiền hóa đơn.");

            // Bước 3: Tạo hóa đơn
            string billCode = GenerateBillCode();
            BillDAL bill = new BillDAL
            {
                UserId = userId,
                CustomerId = customerId,
                Code = billCode,
                CreatedAt = DateTime.Now,
                TotalAmount = totalAmount,
                DiscountAmount = discountAmount,
                Status = "completed"
            };

            int billId = BillDAL.Insert(bill);
            if (billId <= 0)
                throw new InvalidOperationException("Không thể tạo hóa đơn.");

            // Bước 4: Tạo chi tiết hóa đơn
            foreach (var item in items)
            {
                BillDetailDAL detail = new BillDetailDAL
                {
                    BillId = billId,
                    ProductDetailId = item.ProductDetailId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.Quantity * item.UnitPrice
                };
                BillDetailDAL.Insert(detail);
            }

            // Bước 5: Trừ tồn kho
            foreach (var item in items)
            {
                ProductDetailDAL.UpdateStock(item.ProductDetailId, -item.Quantity);
            }

            // Bước 6: Tích điểm cho khách hàng thành viên
            if (customerId.HasValue && customerId.Value > 0)
            {
                decimal amountAfterDiscount = totalAmount - discountAmount;
                CustomerBLL.AccumulatePoints(customerId.Value, amountAfterDiscount);
            }

            return billId;
        }

        /// <summary>
        /// Hủy hóa đơn và hoàn lại tồn kho
        /// </summary>
        public static bool CancelBill(int billId)
        {
            if (billId <= 0) throw new ArgumentException("ID hóa đơn không hợp lệ.");

            BillDAL bill = BillDAL.GetById(billId);
            if (bill == null) throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            if (bill.Status == "cancelled")
                throw new InvalidOperationException("Hóa đơn đã được hủy trước đó.");

            // Lấy chi tiết để hoàn kho
            List<BillDetailDAL> details = BillDetailDAL.GetByBillId(billId);
            foreach (BillDetailDAL d in details)
            {
                ProductDetailDAL.UpdateStock(d.ProductDetailId, d.Quantity); // Hoàn lại kho
            }

            // Cập nhật trạng thái hóa đơn
            bill.Status = "cancelled";
            return BillDAL.Update(bill);
        }

        private static string GenerateBillCode()
        {
            return "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
