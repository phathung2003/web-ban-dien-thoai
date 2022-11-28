using Giao_an.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Giao_an.Controllers
{
    [AdminOnly]
    public class SaleController : Controller
    {
        // GET: Sale
        GiaoAnEntities database = new GiaoAnEntities();
        public ActionResult SaleMain()
        {
            return View(database.Sales.ToList());
        }

        public ActionResult SaleAdd()
        {
            Sale sale = new Sale();
            return View(sale);
        }

        public ActionResult SaleEdit(int ID)
        {
            return View(database.Sales.Where(stt => stt.IDSale == ID).FirstOrDefault());
        }

        public ActionResult SaleDelete(int ID)
        {
            return View(database.Sales.Where(stt => stt.IDSale == ID).FirstOrDefault());
        }


        [HttpPost]
        public ActionResult SaleAdd(Sale sale)
        {
            sale.Expired = DateTime.Now;
            if (Session["ID"] !=null)
            sale.IDAddPerson = Convert.ToInt32(Session["ID"]);
            database.Sales.Add(sale);
            database.SaveChanges();
            return RedirectToAction("SaleMain");
        }

        [HttpPost]
        public ActionResult SaleEdit(Sale sale)
        {
            database.Entry(sale).State = System.Data.Entity.EntityState.Modified;
            database.SaveChanges();
            return RedirectToAction("SaleMain");
        }

        [HttpPost]
        public ActionResult SaleDelete(int ID, Sale sale)
        {
            try
            {
                sale = database.Sales.Where(s => s.IDSale == ID).FirstOrDefault();
                database.Sales.Remove(sale);
                database.SaveChanges();
                return RedirectToAction("SaleMain");
            }
            catch
            {
                return Content("Lỗi xoá mã giảm giá ! - Dữ liệu đang được dùng cho bảng khác");
            }
        }
    }
}