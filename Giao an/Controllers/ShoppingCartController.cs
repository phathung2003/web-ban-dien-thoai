using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using Giao_an.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Giao_an.Controllers
{
    public class ShoppingCartController : Controller
    {
        GiaoAnEntities database = new GiaoAnEntities();
       
        public ActionResult ShowCart()
        {
            if (Session["Cart"] == null)
                return View("EmptyCart");
            Cart item = Session["Cart"] as Cart;
            return View(item);
        }

        //Action Tạo mới giỏ hàng
        public Cart GetCart()
        {
            Cart cart = Session["Cart"] as Cart;
            if (cart == null || Session["Cart"] == null)
            {
                cart = new Cart();
                Session["Cart"] = cart;
            }
            return cart;
        }

        //Action thêm product vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            //Lấy product theo ID
            var product = database.Products.SingleOrDefault(s => s.IDProduct == id);
            if (product != null)
            {
                GetCart().AddProductCart(product);
            }
            return RedirectToAction("showCart", "ShoppingCart");
        }

        //Cập nhật số lượng
        public ActionResult UpdateCartQuantity(FormCollection form)
        {
            Cart cart = Session["Cart"] as Cart;
            int ID = int.Parse(form["IDProduct"]);
            int Quantity = int.Parse(form["CartQuantity"]);
            cart.UpdateQuantity(ID, Quantity);
            return RedirectToAction("ShowCart", "ShoppingCart");

        }


        //Xoá sản phẩm
        public ActionResult RemoveCart(int id)
        {
            Cart cart = Session["Cart"] as Cart;
            cart.RemoveCartItem(id);
            return RedirectToAction("ShowCart", "ShoppingCart");
        }


        //Icon giỏ hàng
        public PartialViewResult BagCart()
        {
            int total_quantity_item = 0;
            Cart cart = Session["Cart"] as Cart;
            if (cart != null)
                total_quantity_item = cart.TotalQuantity();
            ViewBag.QuantityCart = total_quantity_item;
            return PartialView("BagCart");
        }

        public ActionResult CheckOut(FormCollection form)
        {
            try
            {
                Cart cart = Session["Cart"] as Cart;

                //Bảng hoá đơn sản phẩm
                Order order = new Order();

                order.CustomerName = form["Name"];
                order.Phone = form["Phone"];
                order.DeliveryAddress = form["DeliveryAddress"];


                var checkbox = Request.Form["XuatHoaDon"];
                if (checkbox.Contains("true"))
                {
                    order.XuatHoaDon = "Có";
                }
                else
                {
                    order.XuatHoaDon = "Không";
                }



                order.OrderDate = DateTime.Now;
                order.State = "Đang chờ";
                order.Total = 0;

                foreach (var item in cart.Items)
                {
                    //Lưu dòng sản phẩm vào bảng Chi tiết Hoá đơn
                    OrderDetail detail = new OrderDetail();
                    detail.IDOrder = order.IDOrder;
                    detail.IDProduct = item.product.IDProduct;
                    detail.Price = (double)item.product.Price;
                    detail.Quantity = item.quantity;
                    detail.Total = (double)item.product.Price * item.quantity;
                    order.Total = order.Total + detail.Total;
                    database.OrderDetails.Add(detail);

                    // -- Xử lý cập nhật lại số lượng tồn trong bảng Product -- //
                    //Lấy ID Product đang có trong giỏ hàng
                    foreach (var p in database.Products.Where(s => s.IDProduct == detail.IDProduct))
                    {
                        var updateQuantity = p.Inventory - item.quantity; //Số lượng tồn mới = Số lượng tồn - Số đã mua
                        p.Inventory = updateQuantity;
                        p.Sold = p.Sold + item.quantity;
                    }
                }

                //Mã giảm giá (không bắt buộc)
                string saleCode = form["SaleCode"];
                if (!string.IsNullOrWhiteSpace(saleCode))
                {
                    DateTime today = DateTime.Today;
                    Sale sale = database.Sales.Where(s => s.SaleName == saleCode && s.SaleInventory > 0
                        && (s.Expired == null || s.Expired >= today)).FirstOrDefault();
                    if (sale == null)
                        return Content("Mã giảm giá không tồn tại, đã hết lượt hoặc hết hạn !");

                    order.IDSale = sale.IDSale;
                    order.Total = Math.Max(0, order.Total.Value - (sale.Condition ?? 0));
                    sale.SaleInventory--;
                }

                database.Orders.Add(order);
                if (!cart.Items.Any() || !database.Entry(order).GetValidationResult().IsValid)
                    return Content("Giỏ hàng trống hoặc thiếu thông tin khách hàng !");

                if (Session["ID"] != null)
                {
                    order.IDAccount = Convert.ToInt32(Session["ID"]);
                    Account account = database.Accounts.Find(order.IDAccount);
                    account.TotalSpent = (account.TotalSpent ?? 0) + order.Total;
                }

                //Đơn hàng đã kiểm tra ở trên; tắt kiểm tra khi lưu vì tài khoản cũ có mật khẩu dưới 8 ký tự sẽ bị chặn
                database.Configuration.ValidateOnSaveEnabled = false;
                //Lưu một lần để đơn hàng và tổng chi tiêu cùng thành công hoặc cùng thất bại
                database.SaveChanges();

                cart.ClearCart();
                return RedirectToAction("CheckOutSuccess", "ShoppingCart");
            }
            catch
            {
                return Content("Lỗi thanh toán - Xin kiểm tra thông tin khách hàng...Xin cảm ơn.");
            }
        }


        //Thanh toán thành công
        public ActionResult CheckOutSuccess()
        {
            return View();
        }
    }
}