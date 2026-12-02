using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangQuanAo.Utils;

namespace QuanLyCuaHangQuanAo.DAL
{
    public class TopSellingProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class MonthlyRevenueDTO
    {
        public int Month { get; set; }
        public decimal Revenue { get; set; }
    }

    public class BillViewModelDTO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount => TotalAmount - DiscountAmount;
        public string Status { get; set; }
        public string StaffName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
    }

    public class BillDetailViewModelDTO
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public string ProductName { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public string Barcode { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class StatisticsDAL
    {
        public static List<TopSellingProductDTO> GetTopSellingProducts(int top = 5)
        {
            List<TopSellingProductDTO> list = new List<TopSellingProductDTO>();
            string sql = $@"
                SELECT TOP {top} 
                    p.id AS ProductId, 
                    p.name AS ProductName, 
                    p.selling_price AS Price, 
                    ISNULL(SUM(bd.quantity), 0) AS TotalSold, 
                    ISNULL(SUM(bd.total_price), 0) AS TotalRevenue
                FROM bill_details bd
                JOIN product_details pd ON bd.product_detail_id = pd.id
                JOIN products p ON pd.product_id = p.id
                JOIN bills b ON bd.bill_id = b.id
                WHERE UPPER(b.status) IN ('PAID', 'COMPLETED')
                GROUP BY p.id, p.name, p.selling_price
                ORDER BY TotalSold DESC";

            DataTable dt = DBUtil.queryDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TopSellingProductDTO
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    ProductName = row["ProductName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    TotalSold = Convert.ToInt32(row["TotalSold"]),
                    TotalRevenue = Convert.ToDecimal(row["TotalRevenue"])
                });
            }
            return list;
        }

        public static List<MonthlyRevenueDTO> GetMonthlyRevenue(int year)
        {
            List<MonthlyRevenueDTO> list = new List<MonthlyRevenueDTO>();
            // Khởi tạo đủ 12 tháng với doanh thu = 0
            for (int m = 1; m <= 12; m++)
            {
                list.Add(new MonthlyRevenueDTO { Month = m, Revenue = 0 });
            }

            string sql = @"
                SELECT 
                    MONTH(created_at) AS Month, 
                    SUM(total_amount - discount_amount) AS Revenue
                FROM bills
                WHERE YEAR(created_at) = @1 AND UPPER(status) IN ('PAID', 'COMPLETED')
                GROUP BY MONTH(created_at)
                ORDER BY MONTH(created_at)";

            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { year });
            foreach (DataRow row in dt.Rows)
            {
                int month = Convert.ToInt32(row["Month"]);
                decimal rev = Convert.ToDecimal(row["Revenue"]);
                var item = list.Find(x => x.Month == month);
                if (item != null) item.Revenue = rev;
            }
            return list;
        }

        public static List<BillViewModelDTO> GetBillsWithDetails(DateTime? fromDate = null, DateTime? toDate = null, string keyword = null)
        {
            List<BillViewModelDTO> list = new List<BillViewModelDTO>();
            string sql = @"
                SELECT 
                    b.id, b.code, b.created_at, b.total_amount, b.discount_amount, b.status,
                    u.full_name AS StaffName,
                    ISNULL(c.name, N'Khách lẻ') AS CustomerName,
                    ISNULL(c.phone, '') AS CustomerPhone
                FROM bills b
                JOIN users u ON b.user_id = u.id
                LEFT JOIN customers c ON b.customer_id = c.id
                WHERE 1=1 ";

            List<object> parameters = new List<object>();
            int paramIndex = 1;

            if (fromDate.HasValue)
            {
                sql += $" AND b.created_at >= @{paramIndex++}";
                parameters.Add(fromDate.Value.Date);
            }
            if (toDate.HasValue)
            {
                sql += $" AND b.created_at < @{paramIndex++}";
                parameters.Add(toDate.Value.Date.AddDays(1));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                sql += $" AND (b.code LIKE @{paramIndex} OR u.full_name LIKE @{paramIndex} OR c.name LIKE @{paramIndex} OR c.phone LIKE @{paramIndex})";
                parameters.Add("%" + keyword.Trim() + "%");
                paramIndex++;
            }

            sql += " ORDER BY b.created_at DESC";

            DataTable dt = DBUtil.queryDataTable(sql, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BillViewModelDTO
                {
                    Id = Convert.ToInt32(row["id"]),
                    Code = row["code"].ToString(),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    TotalAmount = Convert.ToDecimal(row["total_amount"]),
                    DiscountAmount = Convert.ToDecimal(row["discount_amount"]),
                    Status = row["status"].ToString(),
                    StaffName = row["StaffName"].ToString(),
                    CustomerName = row["CustomerName"].ToString(),
                    CustomerPhone = row["CustomerPhone"].ToString()
                });
            }
            return list;
        }

        public static List<BillDetailViewModelDTO> GetBillItemDetails(int billId)
        {
            List<BillDetailViewModelDTO> list = new List<BillDetailViewModelDTO>();
            string sql = @"
                SELECT 
                    bd.id, bd.bill_id, bd.quantity, bd.unit_price, bd.total_price,
                    pd.barcode, pd.size, pd.color,
                    p.name AS ProductName
                FROM bill_details bd
                JOIN product_details pd ON bd.product_detail_id = pd.id
                JOIN products p ON pd.product_id = p.id
                WHERE bd.bill_id = @1";

            DataTable dt = DBUtil.queryDataTable(sql, new List<object> { billId });
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BillDetailViewModelDTO
                {
                    Id = Convert.ToInt32(row["id"]),
                    BillId = Convert.ToInt32(row["bill_id"]),
                    ProductName = row["ProductName"].ToString(),
                    Size = row["size"].ToString(),
                    Color = row["color"].ToString(),
                    Barcode = row["barcode"].ToString(),
                    Quantity = Convert.ToInt32(row["quantity"]),
                    UnitPrice = Convert.ToDecimal(row["unit_price"]),
                    TotalPrice = Convert.ToDecimal(row["total_price"])
                });
            }
            return list;
        }
    }
}
