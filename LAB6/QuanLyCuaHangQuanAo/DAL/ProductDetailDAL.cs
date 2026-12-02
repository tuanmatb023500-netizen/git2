using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class ProductDetailDAL
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public int QuantityInStock { get; set; }

        public ProductDetailDAL() { }

        public ProductDetailDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            ProductId = Convert.ToInt32(row["product_id"]);
            Barcode = row["barcode"].ToString();
            Size = row["size"].ToString();
            Color = row["color"].ToString();
            QuantityInStock = Convert.ToInt32(row["quantity_in_stock"]);
        }

        public static List<ProductDetailDAL> GetAll()
        {
            List<ProductDetailDAL> list = new List<ProductDetailDAL>();
            string sql = "SELECT * FROM product_details";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ProductDetailDAL(row));
            }
            return list;
        }

        public static ProductDetailDAL GetById(int id)
        {
            string sql = "SELECT * FROM product_details WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new ProductDetailDAL(dt.Rows[0]);
            }
            return null;
        }

        public static ProductDetailDAL GetByBarcode(string barcode)
        {
            string sql = "SELECT * FROM product_details WHERE barcode = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { barcode });
            if (dt.Rows.Count > 0)
            {
                return new ProductDetailDAL(dt.Rows[0]);
            }
            return null;
        }

        public static int Insert(ProductDetailDAL entity)
        {
            string sql = @"INSERT INTO product_details (product_id, barcode, size, color, quantity_in_stock) 
                           VALUES (@1, @2, @3, @4, @5); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.ProductId,
                entity.Barcode,
                entity.Size,
                entity.Color,
                entity.QuantityInStock
            });
            return Convert.ToInt32(result);
        }

        public static bool Update(ProductDetailDAL entity)
        {
            string sql = @"UPDATE product_details 
                           SET product_id = @1, barcode = @2, size = @3, color = @4, quantity_in_stock = @5 
                           WHERE id = @6";
            int rows = DBUtil.executeNonQuery(sql, new List<object> {
                entity.ProductId,
                entity.Barcode,
                entity.Size,
                entity.Color,
                entity.QuantityInStock,
                entity.Id
            });
            return rows > 0;
        }

        public static bool UpdateStock(int id, int quantityDelta)
        {
            string sql = "UPDATE product_details SET quantity_in_stock = quantity_in_stock + @1 WHERE id = @2 AND quantity_in_stock + @1 >= 0";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { quantityDelta, id });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM product_details WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }
    }
}
