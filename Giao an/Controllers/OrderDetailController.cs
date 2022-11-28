using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;

namespace Giao_an.Controllers
{
    [AdminOnly]
    public class OrderDetailController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();

        //Lấy top 8 sản phẩm
        [AllowAnonymous]
        public PartialViewResult GroupByTop8()
        {
            return PartialView(database.Products.OrderByDescending(s => s.Sold).Take(8));
        }

        //Danh sách mua hàng
        public ActionResult OrderMain()
        {
            return View(database.Orders.ToList());
        }

        //Danh sách mua hàng chi tiết
        public ActionResult OrderDetail(int ID)
        {
            Order order = database.Orders.Find(ID);
            if (order == null)
                return HttpNotFound();
            ViewBag.TotalMoney = $"{order.Total:###,###}";
            return View(database.OrderDetails.Where(s => s.IDOrder == ID).OrderByDescending(s => s.IDProduct));
        }

        //Trạng thái
        public ActionResult Status(int ID)
        {
            Order order = database.Orders.Find(ID);
            if (order == null)
                return HttpNotFound();
            return View(order);
        }

        public PartialViewResult OrderDetail2(int ID)
        {
            Order order = database.Orders.Find(ID);
            ViewBag.TotalMoney2 = $"{order.Total:###,###}";
            return PartialView(database.OrderDetails.Where(s => s.IDOrder == ID).OrderByDescending(s => s.IDProduct));
        }
        [HttpPost]
        public ActionResult Status(Order order, string btn)
        {
            Order test = database.Orders.Where(s => s.IDOrder == order.IDOrder).FirstOrDefault();
            if (test == null)
                return HttpNotFound();

            if (btn == "InProgress")
                test.State = "Đang xử lý";

            if (btn == "Denied")
                test.State = "Huỷ đơn";

            if (btn == "Delivery")
                test.State = "Đang giao hàng";

            if (btn == "Completed")
                test.State = "Hoàn thành";


            database.Entry(test).State = System.Data.Entity.EntityState.Modified;
            database.SaveChanges();

            return RedirectToAction("OrderMain");
        }
        
    }
}