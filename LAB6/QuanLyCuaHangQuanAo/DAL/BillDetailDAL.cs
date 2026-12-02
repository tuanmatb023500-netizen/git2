using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class BillDetailDAL
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public int ProductDetailId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public BillDetailDAL() { }

        public BillDetailDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            BillId = Convert.ToInt32(row["bill_id"]);
            ProductDetailId = Convert.ToInt32(row["product_detail_id"]);
            Quantity = Convert.ToInt32(row["quantity"]);
            UnitPrice = Convert.ToDecimal(row["unit_price"]);
            TotalPrice = Convert.ToDecimal(row["total_price"]);
        }

        public static List<BillDetailDAL> GetByBillId(int billId)
        {
            List<BillDetailDAL> list = new List<BillDetailDAL>();
            string sql = "SELECT * FROM bill_details WHERE bill_id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { billId });
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BillDetailDAL(row));
            }
            return list;
        }

        public static int Insert(BillDetailDAL entity)
        {
            string sql = @"INSERT INTO bill_details (bill_id, product_detail_id, quantity, unit_price, total_price) 
                           VALUES (@1, @2, @3, @4, @5); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.BillId,
                entity.ProductDetailId,
                entity.Quantity,
                entity.UnitPrice,
                entity.TotalPrice
            });
            return Convert.ToInt32(result);
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM bill_details WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }
    }
}
