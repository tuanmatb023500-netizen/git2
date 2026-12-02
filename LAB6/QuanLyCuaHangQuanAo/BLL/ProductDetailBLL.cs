using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Chi tiết sản phẩm (biến thể: màu, size, tồn kho)
    /// </summary>
    public class ProductDetailBLL
    {
        /// <summary>
        /// Lấy tất cả biến thể sản phẩm
        /// </summary>
        public static List<ProductDetailDAL> GetAll()
        {
            return ProductDetailDAL.GetAll();
        }

        /// <summary>
        /// Lấy biến thể theo ID
        /// </summary>
        public static ProductDetailDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return ProductDetailDAL.GetById(id);
        }

        /// <summary>
        /// Tìm biến thể theo barcode
        /// </summary>
        public static ProductDetailDAL GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                throw new ArgumentException("Barcode không được để trống.");
            return ProductDetailDAL.GetByBarcode(barcode.Trim());
        }

        /// <summary>
        /// Lấy tất cả biến thể của một sản phẩm
        /// </summary>
        public static List<ProductDetailDAL> GetByProductId(int productId)
        {
            if (productId <= 0) throw new ArgumentException("ID sản phẩm không hợp lệ.");
            List<ProductDetailDAL> all = ProductDetailDAL.GetAll();
            List<ProductDetailDAL> result = new List<ProductDetailDAL>();
            foreach (ProductDetailDAL d in all)
            {
                if (d.ProductId == productId) result.Add(d);
            }
            return result;
        }

        /// <summary>
        /// Thêm biến thể sản phẩm
        /// </summary>
        public static bool Insert(ProductDetailDAL entity)
        {
            ValidateDetail(entity);
            int newId = ProductDetailDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Cập nhật biến thể sản phẩm
        /// </summary>
        public static bool Update(ProductDetailDAL entity)
        {
            if (entity.Id <= 0) throw new ArgumentException("ID không hợp lệ.");
            ValidateDetail(entity);
            return ProductDetailDAL.Update(entity);
        }

        /// <summary>
        /// Nhập kho: tăng số lượng tồn kho
        /// </summary>
        public static bool ImportStock(int id, int quantity)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            if (quantity <= 0) throw new ArgumentException("Số lượng nhập kho phải > 0.");
            return ProductDetailDAL.UpdateStock(id, quantity);
        }

        /// <summary>
        /// Xuất kho: giảm số lượng tồn kho (dùng khi bán hàng)
        /// </summary>
        public static bool ExportStock(int id, int quantity)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            if (quantity <= 0) throw new ArgumentException("Số lượng xuất kho phải > 0.");

            // Kiểm tra tồn kho đủ không
            ProductDetailDAL detail = ProductDetailDAL.GetById(id);
            if (detail == null) throw new InvalidOperationException("Không tìm thấy biến thể sản phẩm.");
            if (detail.QuantityInStock < quantity)
                throw new InvalidOperationException($"Tồn kho không đủ. Hiện còn: {detail.QuantityInStock}.");

            return ProductDetailDAL.UpdateStock(id, -quantity);
        }

        /// <summary>
        /// Xóa biến thể sản phẩm
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return ProductDetailDAL.Delete(id);
        }

        private static void ValidateDetail(ProductDetailDAL entity)
        {
            if (entity.ProductId <= 0)
                throw new ArgumentException("ID sản phẩm không hợp lệ.");
            if (string.IsNullOrWhiteSpace(entity.Barcode))
                throw new ArgumentException("Barcode không được để trống.");
            if (string.IsNullOrWhiteSpace(entity.Size))
                throw new ArgumentException("Size không được để trống.");
            if (string.IsNullOrWhiteSpace(entity.Color))
                throw new ArgumentException("Màu sắc không được để trống.");
            if (entity.QuantityInStock < 0)
                throw new ArgumentException("Số lượng tồn kho phải >= 0.");
        }
    }
}
