using BusinessObjects.Product;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Procurement;
using BusinessObjects.Stock.Enums;

namespace BusinessObjects.Stock
{
    public class Batch : BaseEntity
    {
        [Key]
        public int BatchID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("GoodsReceiptDetail")]
        public int ReceiptDetailID { get; set; }
        
        public string BatchNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        public BatchStatus Status { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual GoodsReceiptDetail GoodsReceiptDetail { get; set; }
    }
}



