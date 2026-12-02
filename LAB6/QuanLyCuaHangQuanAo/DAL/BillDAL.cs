using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class BillDAL
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? CustomerId { get; set; }
        public string Code { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Status { get; set; }

        public BillDAL() { }

        public BillDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            UserId = Convert.ToInt32(row["user_id"]);
            CustomerId = row["customer_id"] != DBNull.Value ? (int?)Convert.ToInt32(row["customer_id"]) : null;
            Code = row["code"].ToString();
            CreatedAt = Convert.ToDateTime(row["created_at"]);
            TotalAmount = Convert.ToDecimal(row["total_amount"]);
            DiscountAmount = Convert.ToDecimal(row["discount_amount"]);
            Status = row["status"].ToString();
        }

        public static List<BillDAL> GetAll()
        {
            List<BillDAL> list = new List<BillDAL>();
            string sql = "SELECT * FROM bills ORDER BY created_at DESC";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BillDAL(row));
            }
            return list;
        }

        public static BillDAL GetById(int id)
        {
            string sql = "SELECT * FROM bills WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new BillDAL(dt.Rows[0]);
            }
            return null;
        }

        public static int Insert(BillDAL entity)
        {
            string sql = @"INSERT INTO bills (user_id, customer_id, code, created_at, total_amount, discount_amount, status) 
                           VALUES (@1, @2, @3, @4, @5, @6, @7); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.UserId,
                (object)entity.CustomerId ?? DBNull.Value,
                entity.Code,
                entity.CreatedAt,
                entity.TotalAmount,
                entity.DiscountAmount,
                entity.Status
            });
            return Convert.ToInt32(result);
        }

        public static bool Update(BillDAL entity)
        {
            string sql = @"UPDATE bills 
                           SET user_id = @1, customer_id = @2, code = @3, total_amount = @4, discount_amount = @5, status = @6 
                           WHERE id = @7";
            int rows = DBUtil.executeNonQuery(sql, new List<object> {
                entity.UserId,
                (object)entity.CustomerId ?? DBNull.Value,
                entity.Code,
                entity.TotalAmount,
                entity.DiscountAmount,
                entity.Status,
                entity.Id
            });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM bills WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }
    }
}
