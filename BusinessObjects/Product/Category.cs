using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Product
{
    public class Category : BaseEntity
    {
        [Key]
        public int CategoryID { get; set; }
        
        [Required]
        public string CategoryName { get; set; }
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
