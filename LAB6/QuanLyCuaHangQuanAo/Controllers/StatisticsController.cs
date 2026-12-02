using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.BLL;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        // GET: /Statistics/
        // BÀI 2: Thống kê 5 sản phẩm bán chạy nhất & Thống kê doanh thu theo khoảng thời gian
        // BÀI 3: Dữ liệu cho biểu đồ Chart.js
        public IActionResult Index(DateTime? fromDate, DateTime? toDate, int? year)
        {
            int selectedYear = year ?? DateTime.Now.Year;
            ViewBag.SelectedYear = selectedYear;

            // Mặc định khoảng thời gian nếu không chọn: 30 ngày gần nhất
            DateTime defaultTo = DateTime.Today;
            DateTime defaultFrom = defaultTo.AddDays(-30);

            DateTime actualFrom = fromDate ?? defaultFrom;
            DateTime actualTo = toDate ?? defaultTo;

            ViewBag.FromDate = actualFrom.ToString("yyyy-MM-dd");
            ViewBag.ToDate = actualTo.ToString("yyyy-MM-dd");

            // 1. Thống kê hóa đơn theo khoảng thời gian
            List<BillViewModelDTO> billsInRange = StatisticsBLL.GetBillsWithDetails(actualFrom, actualTo, null);
            decimal totalRevenueRange = billsInRange
                .Where(b => string.Equals(b.Status, "PAID", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(b.Status, "completed", StringComparison.OrdinalIgnoreCase))
                .Sum(b => b.FinalAmount);
            int totalOrdersRange = billsInRange.Count;

            ViewBag.TotalRevenueRange = totalRevenueRange;
            ViewBag.TotalOrdersRange = totalOrdersRange;
            ViewBag.BillsInRange = billsInRange;

            // 2. BÀI 2: Thống kê Top 5 sản phẩm thời trang bán chạy nhất
            List<TopSellingProductDTO> topProducts = StatisticsBLL.GetTopSellingProducts(5);
            ViewBag.TopProducts = topProducts;

            // 3. BÀI 3: Chuẩn bị dữ liệu biểu đồ Doanh thu 12 tháng (Chart.js)
            List<MonthlyRevenueDTO> monthlyData = StatisticsBLL.GetMonthlyRevenue(selectedYear);
            List<string> monthLabels = new List<string>();
            List<decimal> monthValues = new List<decimal>();

            foreach (var item in monthlyData)
            {
                monthLabels.Add($"Tháng {item.Month}");
                // Đổi ra đơn vị Triệu VNĐ hoặc VNĐ nguyên bản
                monthValues.Add(Math.Round(item.Revenue / 1000000m, 2));
            }

            // Gán vào ViewBag để View sử dụng @Json.Serialize như đề bài Lab 6
            ViewBag.Labels = monthLabels;
            ViewBag.Values = monthValues;

            // Dữ liệu phụ: Biểu đồ Top 5 sản phẩm
            ViewBag.TopProductLabels = topProducts.Select(p => p.ProductName).ToList();
            ViewBag.TopProductValues = topProducts.Select(p => p.TotalSold).ToList();

            return View();
        }
    }
}
