using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangQuanAo.BLL;
using QuanLyCuaHangQuanAo.DAL;

namespace QuanLyCuaHangQuanAo.Controllers
{
    [Authorize]
    public class BillsController : Controller
    {
        // GET: /Bills/
        // Bài 1: Hiển thị danh sách tất cả đơn hàng
        public IActionResult Index(DateTime? fromDate, DateTime? toDate, string keyword)
        {
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.Keyword = keyword;

            List<BillViewModelDTO> bills = StatisticsBLL.GetBillsWithDetails(fromDate, toDate, keyword);
            return View(bills);
        }

        // GET: /Bills/Details/5
        // Bài 1: Xem chi tiết đơn hàng: danh sách sản phẩm, số lượng, đơn giá, tổng tiền, trạng thái, nhân viên tạo đơn, ngày tạo đơn
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            BillDAL bill = BillBLL.GetById(id);
            if (bill == null)
            {
                return NotFound();
            }

            // Lấy thông tin nhân viên
            UserDAL staff = UserDAL.GetById(bill.UserId);
            ViewBag.StaffName = staff != null ? staff.FullName : "N/A";

            // Lấy thông tin khách hàng
            if (bill.CustomerId.HasValue)
            {
                CustomerDAL customer = CustomerDAL.GetById(bill.CustomerId.Value);
                ViewBag.CustomerName = customer != null ? customer.Name : "Khách lẻ";
                ViewBag.CustomerPhone = customer != null ? customer.Phone : "";
            }
            else
            {
                ViewBag.CustomerName = "Khách lẻ";
                ViewBag.CustomerPhone = "";
            }

            // Lấy danh sách sản phẩm chi tiết
            List<BillDetailViewModelDTO> items = StatisticsBLL.GetBillItemDetails(id);
            ViewBag.Items = items;

            return View(bill);
        }
    }
}
