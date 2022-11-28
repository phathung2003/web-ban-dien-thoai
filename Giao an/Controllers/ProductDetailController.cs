using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;
using PagedList;

namespace Giao_an.Controllers
{
    public class ProductDetailController : Controller
    {
        // GET: ProductDetail
        GiaoAnEntities database = new GiaoAnEntities();

        public ActionResult ProductDetailMain(string category, int? page, double min = double.MinValue, double max = double.MaxValue)
        {
            //Kích thước trang
            int pageSize = 8;
            int pageNum = (page ?? 1);

            Session["Category"] = category;

            if (category == null)
            {
                var productList = database.Products.OrderByDescending(s => s.ProductName);
                return View(productList.ToPagedList(pageNum, pageSize));
            }

            else
            {
                var productList = database.Products.OrderByDescending(x => x.ProductName)
                    .Where(x => x.Category.CategoryName == category);

                return View(productList.ToPagedList(pageNum, pageSize));
            }

        }


        public ActionResult EachProductDetail(int ID)
        {
            var detail = database.Products.Where(s => s.IDProduct == ID).FirstOrDefault();
            if (detail == null)
                return HttpNotFound();
            return View(detail);
        }
        public ActionResult SearchPrice(double min = double.MinValue, double max = double.MaxValue)
        {
            var list = database.Products.Where(p => (double)p.Price >= min && (double)p.Price <= max).ToList();
            return View(list);
        }
    }
}