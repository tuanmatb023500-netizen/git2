using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Sản phẩm
    /// </summary>
    public class ProductBLL
    {
        /// <summary>
        /// Lấy tất cả sản phẩm
        /// </summary>
        public static List<ProductDAL> GetAll()
        {
            return ProductDAL.GetAll();
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// </summary>
        public static ProductDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return ProductDAL.GetById(id);
        }

        /// <summary>
        /// Lấy sản phẩm theo danh mục
        /// </summary>
        public static List<ProductDAL> GetByCategoryId(int categoryId)
        {
            if (categoryId <= 0) throw new ArgumentException("ID danh mục không hợp lệ.");
            return ProductDAL.GetByCategoryId(categoryId);
        }

        /// <summary>
        /// Thêm sản phẩm mới
        /// </summary>
        public static bool Insert(ProductDAL entity)
        {
            ValidateProduct(entity);
            int newId = ProductDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// </summary>
        public static bool Update(ProductDAL entity)
        {
            if (entity.Id <= 0) throw new ArgumentException("ID không hợp lệ.");
            ValidateProduct(entity);
            return ProductDAL.Update(entity);
        }

        /// <summary>
        /// Xóa sản phẩm (kiểm tra không có chi tiết tồn kho)
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");

            // Kiểm tra sản phẩm có biến thể (tồn kho) không
            List<ProductDetailDAL> details = ProductDetailDAL.GetAll();
            List<ProductDetailDAL> productDetails = new List<ProductDetailDAL>();
            foreach (ProductDetailDAL d in details)
            {
                if (d.ProductId == id) productDetails.Add(d);
            }

            if (productDetails.Count > 0)
                throw new InvalidOperationException("Không thể xóa sản phẩm đang có biến thể trong kho.");

            return ProductDAL.Delete(id);
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của sản phẩm
        /// </summary>
        private static void ValidateProduct(ProductDAL entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (entity.Name.Length > 150)
                throw new ArgumentException("Tên sản phẩm không được vượt quá 150 ký tự.");
            if (entity.CategoryId <= 0)
                throw new ArgumentException("Danh mục không hợp lệ.");
            if (entity.ImportPrice < 0)
                throw new ArgumentException("Giá nhập phải >= 0.");
            if (entity.SellingPrice <= 0)
                throw new ArgumentException("Giá bán phải > 0.");
            if (entity.SellingPrice < entity.ImportPrice)
                throw new ArgumentException("Giá bán phải >= giá nhập.");
        }
    }
}
