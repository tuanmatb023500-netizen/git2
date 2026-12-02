using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class CategoryDAL
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }

        public CategoryDAL() { }

        public CategoryDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            Name = row["name"].ToString();
            Active = Convert.ToBoolean(row["active"]);
        }

        public static List<CategoryDAL> GetAll()
        {
            List<CategoryDAL> list = new List<CategoryDAL>();
            string sql = "SELECT * FROM categories";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CategoryDAL(row));
            }
            return list;
        }

        public static CategoryDAL GetById(int id)
        {
            string sql = "SELECT * FROM categories WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new CategoryDAL(dt.Rows[0]);
            }
            return null;
        }

        public static int Insert(CategoryDAL entity)
        {
            string sql = "INSERT INTO categories (name, active) VALUES (@1, @2); SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> { entity.Name, entity.Active });
            return Convert.ToInt32(result);
        }

        public static bool Update(CategoryDAL entity)
        {
            string sql = "UPDATE categories SET name = @1, active = @2 WHERE id = @3";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { entity.Name, entity.Active, entity.Id });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM categories WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }

        // Instance methods for DI injection support
        public List<CategoryDAL> GetAllCategories() => GetAll();
        public CategoryDAL? GetCategoryById(int id) => GetById(id);
        public int InsertCategory(CategoryDAL entity) => Insert(entity);
        public bool UpdateCategory(CategoryDAL entity) => Update(entity);
        public bool DeleteCategory(int id) => Delete(id);
    }
}
