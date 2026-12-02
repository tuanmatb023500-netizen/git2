using System;
using System.Collections.Generic;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.BLL
{
    public class StatisticsBLL
    {
        public static List<TopSellingProductDTO> GetTopSellingProducts(int top = 5)
        {
            if (top <= 0) top = 5;
            return StatisticsDAL.GetTopSellingProducts(top);
        }

        public static List<MonthlyRevenueDTO> GetMonthlyRevenue(int year)
        {
            if (year <= 2000) year = DateTime.Now.Year;
            return StatisticsDAL.GetMonthlyRevenue(year);
        }

        public static List<BillViewModelDTO> GetBillsWithDetails(DateTime? fromDate = null, DateTime? toDate = null, string keyword = null)
        {
            return StatisticsDAL.GetBillsWithDetails(fromDate, toDate, keyword);
        }

        public static List<BillDetailViewModelDTO> GetBillItemDetails(int billId)
        {
            if (billId <= 0) return new List<BillDetailViewModelDTO>();
            return StatisticsDAL.GetBillItemDetails(billId);
        }
    }
}
