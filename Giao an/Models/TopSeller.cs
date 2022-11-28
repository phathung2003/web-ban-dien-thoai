using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Giao_an.Models
{
    public class TopSeller
    {
        public string NameProduct { get; set; }
        public string Image { get; set; }
        public double Price { get; set; }
        public string NameCategory { get; set; }
        public string Description { get; set; }
        [System.ComponentModel.DataAnnotations.Key]
        public int? IDProductDetail { get; set; }
        public double TotalMoney { get; set; }

        public Category category { get; set; }
        public OrderDetail orderDetail { get; set; }
        public int? Top5_Quantity { get; set; }
        public int? sum_Quantity { get; set; }


    }
}