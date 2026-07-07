using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Product
{
    public class Unit : BaseEntity
    {
        [Key]
        public int UnitID { get; set; }
        
        [Required]
        public string UnitName { get; set; }
        public string Symbol { get; set; }

        public virtual ICollection<Product> BaseProducts { get; set; }
        public virtual ICollection<ProductUnit> ProductUnits { get; set; }
    }
}
