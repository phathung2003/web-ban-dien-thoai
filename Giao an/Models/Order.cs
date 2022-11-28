namespace Giao_an.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class Order
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Order()
        {
            this.OrderDetails = new HashSet<OrderDetail>();
        }
        
        [Display(Name ="Mã đơn hàng")]    
        public int IDOrder { get; set; }

        [Display(Name ="Ngày đặt hàng")]
        public Nullable<System.DateTime> OrderDate { get; set; }

        [Display(Name="Tài khoản đặt hàng")]
        public Nullable<int> IDAccount { get; set; }

        [Display(Name="Tên người nhận")]
        [Required(ErrorMessage ="Xin vui lòng nhập tên người nhận !")]
        public string CustomerName { get; set; }

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Xin vui lòng nhập số điện thoại !")]
        public string Phone { get; set; }

        [Display(Name = "Địa chỉ nhận hàng")]
        [Required(ErrorMessage = "Xin vui lòng nhập địa chỉ nhận hàng !")]
        public string DeliveryAddress { get; set; }

        [Display(Name = "Xuất hoá đơn")]
        public string XuatHoaDon { get; set; }

        [Display(Name = "Mã giảm giá")]
        public Nullable<int> IDSale { get; set; }

        [Display(Name ="Tổng số tiền")]
        public Nullable<double> Total { get; set; }

        [Display(Name ="Trạng thái")]
        public string State { get; set; }

        [NotMapped]
        public string SaleCode { get; set; }
        
        public virtual Account Account { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual Sale Sale { get; set; }
    }
}
