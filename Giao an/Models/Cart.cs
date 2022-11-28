using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Giao_an.Models
{
    public class Cart
    {
        List<CartItem> items = new List<CartItem>();


        public IEnumerable<CartItem> Items
        {
            get { return items; }
        }

        public class CartItem
        {
            public int quantity { get; set; }

            public Product product { get; set; }

            public string Error { get; set; }
        }
        
        
        public void AddProductCart(Product add, int soluong = 1)
        {
            var item = Items.FirstOrDefault(s => s.product.IDProduct== add.IDProduct);

            //Nếu giỏ hàng rỗng thì thêm dòng hàng mới vào giỏ
            if (item == null)
            {
                items.Add(new CartItem
                {
                    product = add,
                    quantity = soluong
                });
            }

            //Tổng số lượng trong giỏ hàng được cộng dồn
            else
                item.quantity += soluong;
        }
        
        
        public int TotalQuantity()
        {
            return items.Sum(s => s.quantity);
        }
        
        
        public string TotalMoney()
        {
            var total = items.Sum(s => s.quantity * s.product.Price);
            return $"{(decimal)total:###,### đ}";
        }
        
        
        public void UpdateQuantity(int id, int NewQuantity)
        {
            var item = items.Find(s => s.product.IDProduct == id);
            if (item != null)
            {
                //Nếu số lượng mua nhỏ hơn số lượng tồn
                if (items.Find(s => s.product.Inventory >= NewQuantity) != null)
                {
                    item.quantity = NewQuantity; //Chấp nhận số lượng mua
                    item.Error = null;
                }    

                else
                {
                    item.quantity = 1; //Số lượng mua trả về 1
                    item.Error = "Hàng tồn kho không đủ !";
                }    

            }
        }


        public void RemoveCartItem(int id)
        { 
            items.RemoveAll(s => s.product.IDProduct == id);
        }
        

        public void ClearCart()
        {
            items.Clear();
        }
    }
}