using BusinessObjects.Product;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;

namespace BusinessObjects.Product
{
    public class ProductUnit : BaseEntity
    {
        [Key]
        public int ProductUnitID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Unit")]
        public int UnitID { get; set; }
        
        public decimal ConversionFactor { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Unit Unit { get; set; }
    }
}



