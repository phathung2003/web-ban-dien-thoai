using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;

namespace Giao_an.Controllers
{
    public class LoginController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();

        //Đăng nhập
        public ActionResult Login()
        {
            return View();
        }


        //Đăng ký
        public ActionResult Register()
        {
            return View();
        }

        //Đăng xuất
        public ActionResult LogOut()
        {
            Session.Abandon();
            return RedirectToAction("LogIn", "Login");
        }

        [HttpPost]
        public ActionResult LoginAccount(Account info)
        {
            var check = database.Accounts.
                Where( s => s.Phone == info.Phone && s.Password == info.Password).FirstOrDefault();
            if (check == null)
            {
                ViewBag.ErrorInfo = "* Sai mật khẩu hoặc tài khoản không tồn tại !";
                return View("Login");
            }
            else
            {
                string NameCustomer = check.Name;

                var names = NameCustomer.Split(' ');
                Session["Name"] = names[names.Length - 1].ToString();

                int ID = check.IDAccount;
                Session["ID"] = ID.ToString();
                Session["Phone"]= check.Phone;
                Order temp = new Order();

                Session["Role"] = check.Role.ToString();
                if (check.Role == "Admin")
                    return RedirectToAction("ProductMain", "Product");
                else
                    return RedirectToAction("ProductDetailMain", "ProductDetail");


            }
        }

        [HttpPost]
        public ActionResult Register(Account info)
        {
            if (info.Role == "Admin" && Session["Role"] as string != "Admin")
                ModelState.AddModelError("Role", "Bạn không có quyền tạo tài khoản Admin !");

            if (ModelState.IsValid)
            {
                var check_account = database.Accounts.Where(s => s.Phone == info.Phone || s.Email == info.Email).FirstOrDefault();
                if (check_account == null) // Chưa có tài khoản
                {
                    database.Configuration.ValidateOnSaveEnabled = false;
                    info.TotalSpent = 0;
                    database.Accounts.Add(info);
                    database.SaveChanges();
                    if (Session["Role"] != null && Session["Role"].ToString() == "Admin")
                        return RedirectToAction("ProductMain","Product");
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.ErrorRegister = "Tài khoản đã tồn tại";
                    return View();
                }
            }
            return View();
        }
    }
}