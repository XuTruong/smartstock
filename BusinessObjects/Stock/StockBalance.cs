using BusinessObjects.Product;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Warehouse;

namespace BusinessObjects.Stock
{
    public class StockBalance : BaseEntity
    {
        [Key]
        public int StockBalanceID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Batch")]
        public int? BatchID { get; set; }
        
        [ForeignKey("StorageLocation")]
        public int LocationID { get; set; }
        
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime? LastUpdated { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Batch Batch { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
    }
}



