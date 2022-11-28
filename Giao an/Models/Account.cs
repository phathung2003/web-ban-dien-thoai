namespace Giao_an.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class Account
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Account()
        {
            this.Orders = new HashSet<Order>();
            this.Categories = new HashSet<Category>();
            this.Products = new HashSet<Product>();
            this.Sales = new HashSet<Sale>();
        }
        
        [Display(Name="Mã ID")]            
        public int IDAccount { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage ="Xin vui lòng nhập tên !")]
        public string Name { get; set; }

        [Display(Name="Số điện thoại")]
        [Required(ErrorMessage = "Xin vui lòng nhập số điện thoại !")]
        public string Phone { get; set; }


        [Display(Name = "Email")]
        [Required(ErrorMessage = "Xin vui lòng nhập email !")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ !")]
        public string Email { get; set; }


        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Xin vui lòng nhập mật khẩu !")]
        [StringLength(1000,MinimumLength = 8, ErrorMessage = "Mật khẩu phải ít nhất 8 ký tự")]
        [DataType("Password")]
        public string Password { get; set; }

        [Display(Name = "Vai trò")]
        [Required(ErrorMessage = "Xin vui lòng chọn vai trò !")]
        public string Role { get; set; }


        [Display(Name = "Tổng số tiền đã tiêu")]
        public Nullable<double> TotalSpent { get; set; }


        [NotMapped]
        [Display(Name = "Nhập lại mật khẩu")]
        [Required(ErrorMessage = "Xin vui lòng nhập lại mật khẩu !")]
        [DataType("Password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Mật khẩu không trùng khớp")]
        public string ConfirmPassword { get; set; }


        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Order> Orders { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Category> Categories { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Product> Products { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sales { get; set; }
    }
}
