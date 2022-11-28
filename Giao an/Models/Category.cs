namespace Giao_an.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class Category
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Category()
        {
            this.Products = new HashSet<Product>();
        }
        [Display(Name ="Mã danh mục")]    
        
        public int IDCategory { get; set; }

        [Display(Name = "Tên danh mục")]
        [Required(ErrorMessage ="Xin vui lòng nhập tên danh mục !")]
        public string CategoryName { get; set; }

        [Display(Name = "Người thêm")]
        public Nullable<int> IDAddPerson { get; set; }

        [NotMapped]        
        public List<Category> ListCategory { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Product> Products { get; set; }
        public virtual Account Account { get; set; }
    }
}
