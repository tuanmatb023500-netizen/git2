using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class CustomerDAL
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int Points { get; set; }
        public bool Active { get; set; }

        public CustomerDAL() { }

        public CustomerDAL(DataRow row)
        {
            Id = Convert.ToInt32(row["id"]);
            Code = row["code"].ToString();
            Name = row["name"].ToString();
            Phone = row["phone"].ToString();
            Points = Convert.ToInt32(row["points"]);
            Active = Convert.ToBoolean(row["active"]);
        }

        public static List<CustomerDAL> GetAll()
        {
            List<CustomerDAL> list = new List<CustomerDAL>();
            string sql = "SELECT * FROM customers";
            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CustomerDAL(row));
            }
            return list;
        }

        public static CustomerDAL GetById(int id)
        {
            string sql = "SELECT * FROM customers WHERE id = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { id });
            if (dt.Rows.Count > 0)
            {
                return new CustomerDAL(dt.Rows[0]);
            }
            return null;
        }

        public static CustomerDAL GetByPhone(string phone)
        {
            string sql = "SELECT * FROM customers WHERE phone = @1";
            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { phone });
            if (dt.Rows.Count > 0)
            {
                return new CustomerDAL(dt.Rows[0]);
            }
            return null;
        }

        public static int Insert(CustomerDAL entity)
        {
            string sql = @"INSERT INTO customers (code, name, phone, points, active) 
                           VALUES (@1, @2, @3, @4, @5); 
                           SELECT SCOPE_IDENTITY();";
            object result = DBUtil.executeScalar(sql, new List<object> {
                entity.Code,
                entity.Name,
                entity.Phone,
                entity.Points,
                entity.Active
            });
            return Convert.ToInt32(result);
        }

        public static bool Update(CustomerDAL entity)
        {
            string sql = @"UPDATE customers 
                           SET code = @1, name = @2, phone = @3, points = @4, active = @5 
                           WHERE id = @6";
            int rows = DBUtil.executeNonQuery(sql, new List<object> {
                entity.Code,
                entity.Name,
                entity.Phone,
                entity.Points,
                entity.Active,
                entity.Id
            });
            return rows > 0;
        }

        public static bool AddPoints(int id, int pointsToAdd)
        {
            string sql = "UPDATE customers SET points = points + @1 WHERE id = @2";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { pointsToAdd, id });
            return rows > 0;
        }

        public static bool Delete(int id)
        {
            string sql = "DELETE FROM customers WHERE id = @1";
            int rows = DBUtil.executeNonQuery(sql, new List<object> { id });
            return rows > 0;
        }
    }
}
