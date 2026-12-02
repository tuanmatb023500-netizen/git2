using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    /// <summary>
    /// Business Logic Layer cho Danh mục sản phẩm
    /// </summary>
    public class CategoryBLL
    {
        /// <summary>
        /// Lấy tất cả danh mục
        /// </summary>
        public static List<CategoryDAL> GetAll()
        {
            return CategoryDAL.GetAll();
        }

        /// <summary>
        /// Lấy danh sách danh mục đang hoạt động
        /// </summary>
        public static List<CategoryDAL> GetActive()
        {
            List<CategoryDAL> all = CategoryDAL.GetAll();
            List<CategoryDAL> active = new List<CategoryDAL>();
            foreach (CategoryDAL cat in all)
            {
                if (cat.Active) active.Add(cat);
            }
            return active;
        }

        /// <summary>
        /// Lấy danh mục theo ID
        /// </summary>
        public static CategoryDAL GetById(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            return CategoryDAL.GetById(id);
        }

        /// <summary>
        /// Thêm danh mục mới
        /// </summary>
        public static bool Insert(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên danh mục không được để trống.");

            if (name.Length > 100)
                throw new ArgumentException("Tên danh mục không được vượt quá 100 ký tự.");

            CategoryDAL entity = new CategoryDAL
            {
                Name = name.Trim(),
                Active = true
            };

            int newId = CategoryDAL.Insert(entity);
            return newId > 0;
        }

        /// <summary>
        /// Cập nhật danh mục
        /// </summary>
        public static bool Update(int id, string name, bool active)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên danh mục không được để trống.");

            CategoryDAL entity = new CategoryDAL
            {
                Id = id,
                Name = name.Trim(),
                Active = active
            };

            return CategoryDAL.Update(entity);
        }

        /// <summary>
        /// Xóa danh mục (chỉ xóa được nếu không có sản phẩm liên kết)
        /// </summary>
        public static bool Delete(int id)
        {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ.");

            // Kiểm tra danh mục có sản phẩm không
            List<ProductDAL> products = ProductDAL.GetByCategoryId(id);
            if (products != null && products.Count > 0)
                throw new InvalidOperationException("Không thể xóa danh mục đang có sản phẩm.");

            return CategoryDAL.Delete(id);
        }
    }
}
