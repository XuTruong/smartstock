using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Product
{
    public class Brand : BaseEntity
    {
        [Key]
        public int BrandID { get; set; }
        
        [Required]
        public string BrandName { get; set; }
        public string Country { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
