using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class ProductDAL
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal ImportPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Image { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Active { get; set; } = true;

        // Alias Price map sang SellingPrice để phù hợp với đề bài (LAB 5 gợi ý d.Price)
        public decimal Price
        {
            get => SellingPrice;
            set => SellingPrice = value;
        }

        public ProductDAL() { }

        public ProductDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            Code = row["code"] != DBNull.Value ? row["code"].ToString()! : "";
            CategoryId = Convert.ToInt32(row["category_id"]);
            Name = row["name"] != DBNull.Value ? row["name"].ToString()! : "";
            ImportPrice = row["import_price"] != DBNull.Value ? Convert.ToDecimal(row["import_price"]) : 0;
            SellingPrice = row["selling_price"] != DBNull.Value ? Convert.ToDecimal(row["selling_price"]) : 0;
            Image = row["image"] != DBNull.Value ? row["image"].ToString()! : "";
            Description = row["description"] != DBNull.Value ? row["description"].ToString()! : "";
            Active = row["active"] != DBNull.Value && Convert.ToBoolean(row["active"]);
        }

        public static List<ProductDAL> GetAll()
        {
            List<ProductDAL> list = new List<ProductDAL>();
            string sql = "SELECT * FROM products ORDER BY id DESC";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ProductDAL(row));
            }
            return list;
        }

        public static ProductDAL? GetById(int id)
        {
            string sql = "SELECT * FROM products WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new ProductDAL(dt.Rows[0]);
            }
            return null;
        }

        public static List<ProductDAL> GetByCategoryId(int categoryId)
        {
            List<ProductDAL> list = new List<ProductDAL>();
            string sql = "SELECT * FROM products WHERE category_id = @1 ORDER BY id DESC";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { categoryId });
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ProductDAL(row));
            }
            return list;
        }

        /// <summary>
        /// BÀI 3 - LAB 5: Lọc sản phẩm theo danh mục và tìm kiếm theo tên/mã
        /// </summary>
        public static List<ProductDAL> Search(int? categoryId, string? keyword)
        {
            List<ProductDAL> list = new List<ProductDAL>();
            string sql = "SELECT * FROM products WHERE 1=1";
            List<object> parameters = new List<object>();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                parameters.Add(categoryId.Value);
                sql += $" AND category_id = @{parameters.Count}";
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                parameters.Add("%" + keyword.Trim() + "%");
                sql += $" AND (name LIKE @{parameters.Count} OR code LIKE @{parameters.Count})";
            }

            sql += " ORDER BY id DESC";

            DataTable dt = DBUtil.queryDataTable(sql, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ProductDAL(row));
            }
            return list;
        }

        public static int Insert(ProductDAL entity)
        {
            string sql = @"INSERT INTO products (code, category_id, name, import_price, selling_price, image, description, active) 
                           VALUES (@1, @2, @3, @4, @5, @6, @7, @8); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.Code,
                entity.CategoryId,
                entity.Name,
                entity.ImportPrice,
                entity.SellingPrice,
                (object)entity.Image ?? DBNull.Value,
                (object)entity.Description ?? DBNull.Value,
                entity.Active
            });
            return Convert.ToInt32(result);
        }

        public static bool Update(ProductDAL entity)
        {
            string sql = @"UPDATE products 
                           SET code = @1, category_id = @2, name = @3, import_price = @4, selling_price = @5, image = @6, description = @7, active = @8 
                           WHERE id = @9";
            int rows = DBUtil.executeNonQuery(sql, new List<object> {
                entity.Code,
                entity.CategoryId,
                entity.Name,
                entity.ImportPrice,
                entity.SellingPrice,
                (object)entity.Image ?? DBNull.Value,
                (object)entity.Description ?? DBNull.Value,
                entity.Active,
                entity.Id
            });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM products WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }

        // Instance methods for DI
        public List<ProductDAL> GetAllProducts() => GetAll();
        public ProductDAL? GetProductById(int id) => GetById(id);
    }
}
