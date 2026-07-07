using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Product;
using BusinessObjects.Warehouse;

namespace BusinessObjects.Procurement
{
    public class GoodsReceiptDetail : BaseEntity
    {
        [Key]
        public int ReceiptDetailID { get; set; }
        
        [ForeignKey("GoodsReceipt")]
        public int ReceiptID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("StorageLocation")]
        public int LocationID { get; set; }
        
        [ForeignKey("Unit")]
        public int UnitID { get; set; }
        
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal ConversionRate { get; set; }
        public int InventoryQuantity { get; set; }
        public decimal InventoryUnitPrice { get; set; }

        public virtual GoodsReceipt GoodsReceipt { get; set; }
        public virtual ProductVariant ProductVariant { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual Unit Unit { get; set; }
        
        public virtual ICollection<ReceiptDetailSerial> Serials { get; set; }
    }
}



