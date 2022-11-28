using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using Giao_an.Models;
using PagedList;
using PagedList.Mvc;

namespace Giao_an.Controllers
{
    [AdminOnly]
    public class ProductController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();


        //Trang quản lý sản phẩm
        public ActionResult ProductMain(string NameSearch,string sortOrder)
        {
            ViewBag.CategorySort = String.IsNullOrEmpty(sortOrder) ? "Order" : "";

            if (sortOrder == "Order")
                return View(database.Products.OrderByDescending(x => x.IDCategory).ThenByDescending(x => x.ProductName).ToList());

            if (NameSearch == null || sortOrder=="ID")
                return View(database.Products.ToList());


            else
                return View(database.Products.Where(s => s.ProductName.Contains(NameSearch)).ToList());
        }

        //Thêm sản phẩm
        public ActionResult ProductAdd()
        {
            List<Product> ProductList = database.Products.ToList();
            ViewBag.ProductList = new SelectList(ProductList, "CategoryMain");
            Product product = new Product();
            return View(product);
        }


        //Chỉnh sửa sản phẩm
        public ActionResult ProductEdit(int ID)
        {
            return View(database.Products.Where(stt => stt.IDProduct == ID).FirstOrDefault());
        }


        //Chi tiết sản phẩm
        public ActionResult ProductDetail(int ID)
        {
            Product product = database.Products.Where(stt => stt.IDProduct == ID).FirstOrDefault();
            if (product == null)
                return HttpNotFound();
            return View(product);
        }


        //Xoá sản phẩm
        public ActionResult ProductDelete(int ID)
        {
            Product product = database.Products.Where(stt => stt.IDProduct == ID).FirstOrDefault();
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        public ActionResult SelectCategory(int IDCategory = 0)
        {
            Category listItem = new Category();
            listItem.IDCategory = IDCategory;
            listItem.ListCategory = database.Categories.ToList<Category>();
            return PartialView(listItem);
        }



        [HttpPost]
        public ActionResult ProductAdd(Product item)
        {
            //Kiểm tra sản phẩm có tồn tại chưa
            var style_check = database.Products.Where(s => s.ProductName.ToUpper() == item.ProductName.ToUpper()).FirstOrDefault();
            try
            {
                //Nếu chưa có sẽ tạo mới
                if (style_check == null)
                {
                    if (item.SaveChoice == "Upload")
                    {
                        if (item.UploadImage != null)
                        {
                            string filename = Path.GetFileNameWithoutExtension(item.UploadImage.FileName);
                            string extent = Path.GetExtension(item.UploadImage.FileName);
                            filename = filename + extent;
                            item.Image = "~/Content/Picture/Product/" + filename;
                            item.UploadImage.SaveAs(Path.Combine(Server.MapPath("~/Content/Picture/Product/"), filename));
                        }
                    }

                    item.Sold = 0;

                    if (item.Image == null)
                    {
                        ViewBag.StyleError = "Vui lòng nhập file đúng !";
                        return View(item);
                    }
                    item.IDAddPerson = Convert.ToInt32(Session["ID"]);
                    database.Products.Add(item);
                    database.SaveChanges();
                    return RedirectToAction("ProductMain");
                }
                else
                {
                    ViewBag.StyleError = "Mã sản phẩm đã tồn tại !";
                    return View(item);
                }
            }
            catch
            {
                return View(item);
            }
        }



        [HttpPost]
        public ActionResult ProductEdit(Product info, Category category)
        {


            info.IDCategory = category.IDCategory;


            if (info.SaveChoice == "Upload")
            {
                if (info.UploadImage != null)
                {
                    string filename = Path.GetFileNameWithoutExtension(info.UploadImage.FileName);
                    string extent = Path.GetExtension(info.UploadImage.FileName);
                    filename = filename + extent;
                    info.Image = "~/Content/Picture/Product/" + filename;
                    info.UploadImage.SaveAs(Path.Combine(Server.MapPath("~/Content/Picture/Product/"), filename));
                }
                else
                {
                    Session["EditError"] = "Chỉnh sửa thất bại";
                    return RedirectToAction("ProductMain");
                }
            }

            var entry = database.Entry(info);
            entry.State = System.Data.Entity.EntityState.Modified;
            //Form không gửi hai cột này, giữ nguyên giá trị cũ
            entry.Property(s => s.Sold).IsModified = false;
            entry.Property(s => s.IDAddPerson).IsModified = false;

            if (!entry.GetValidationResult().IsValid)
            {
                Session["EditError"] = "Chỉnh sửa thất bại";
                return RedirectToAction("ProductMain");
            }

            database.SaveChanges();
            Session["EditError"] = null;
            return RedirectToAction("ProductMain");

        }


        [HttpPost]
        public ActionResult ProductDelete(int ID, Product info)
        {
            try
            {
                info = database.Products.Where(s => s.IDProduct == ID).FirstOrDefault();
                database.Products.Remove(info);
                database.SaveChanges();
                return RedirectToAction("ProductMain");
            }
            catch
            {
                return Content("Lỗi xoá sản phẩm ! - Dữ liệu đang được dùng cho bảng khác");
            }
        }
    }
}   