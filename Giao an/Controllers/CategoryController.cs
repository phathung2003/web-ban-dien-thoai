using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;
namespace Giao_an.Controllers
{
    [AdminOnly]
    public class CategoryController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();

        //Màn hình hiện danh mục sản phẩm
        public ActionResult CategoryMain(string NameSearch)
        {
            if (NameSearch == null)
                return View(database.Categories.ToList());
            else
                return View(database.Categories.Where(s => s.CategoryName.Contains(NameSearch)).ToList());
        }


        //Tạo danh mục sản phẩm
        public ActionResult CategoryCreate()
        {
            List<Category> newStuff = database.Categories.ToList();
            ViewBag.newStuff = new SelectList(newStuff, "CategoryMain");
            Category category = new Category();
            return View(category);
        }


        //Chỉnh sửa danh mục sản phẩm
        public ActionResult CategoryEdit(int ID)
        {
            return View(database.Categories.Where(stt => stt.IDCategory == ID).FirstOrDefault());
        }


        //Xoá danh mục sản phẩm
        public ActionResult CategoryDelete(int ID)
        {
            return View(database.Categories.Where(stt => stt.IDCategory == ID).FirstOrDefault());
        }

        [AllowAnonymous]
        public PartialViewResult CategoryPartial()
        {
            var categoryList = database.Categories.ToList();
            return PartialView(categoryList);
        }


        [HttpPost]
        public ActionResult CategoryCreate(Category category)
        {
            List<Category> newStuff = database.Categories.ToList();
            try
            {
                if (category.CategoryName != null)
                {
                    var Name = Path.GetFileNameWithoutExtension(category.CategoryName);
                    ViewBag.newCategory = new SelectList(newStuff, "IDCategory");
                    database.Categories.Add(category);
                    database.SaveChanges();
                    return RedirectToAction("CategoryMain");
                }
                
                else
                {
                    return View();
                }    
            }
            catch
            {
                return Content("Lỗi thêm danh mục !");
            }
        }

        [HttpPost]
        public ActionResult CategoryEdit(Category info)
        {
            database.Entry(info).State = System.Data.Entity.EntityState.Modified;
            database.SaveChanges();
            return RedirectToAction("CategoryMain");
        }

        [HttpPost]
        public ActionResult CategoryDelete(int ID, Category info)
        {
            try
            {
                info = database.Categories.Where(s => s.IDCategory == ID).FirstOrDefault();
                database.Categories.Remove(info);
                database.SaveChanges();
                return RedirectToAction("CategoryMain");
            }
            catch
            {
                return Content("Lỗi xoá danh mục ! - Dữ liệu đang được dùng cho bảng khác");
            }
        }
    }
}