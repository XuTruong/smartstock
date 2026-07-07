using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Product.Enums;

namespace BusinessObjects.Product
{
    public class Product : BaseEntity
    {
        [Key]
        public int ProductID { get; set; }
        
        [ForeignKey("Category")]
        public int CategoryID { get; set; }
        
        [ForeignKey("Brand")]
        public int BrandID { get; set; }
        
        [ForeignKey("BaseUnit")]
        public int BaseUnitID { get; set; }
        
        public string ImageUrl { get; set; }
        public string ProductName { get; set; }
        
        public TrackingMethod TrackingMethod { get; set; }
        
        public string Description { get; set; }
        public ProductStatus Status { get; set; }

        public virtual Category Category { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual Unit BaseUnit { get; set; }
        
        public virtual ICollection<ProductUnit> ProductUnits { get; set; }
        public virtual ICollection<ProductVariant> ProductVariants { get; set; }
    }
}
