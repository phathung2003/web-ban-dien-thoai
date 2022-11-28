using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;

namespace Giao_an.Controllers
{
    public class HomeController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();

        public  ActionResult MainMenu()
        {
            return RedirectToAction("Home");
        }
        
        public ActionResult Home()
        {
            return View();
        }

        //public ActionResult AdminHome()
        //{
        //    return View();
        //}
    }
}