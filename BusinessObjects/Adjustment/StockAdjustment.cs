using BusinessObjects.Product;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Adjustment.Enums;
using BusinessObjects.Stock;
using BusinessObjects.Warehouse;
using BusinessObjects.Identity;

namespace BusinessObjects.Adjustment
{
    public class StockAdjustment : BaseEntity
    {
        [Key]
        public int AdjustmentID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Batch")]
        public int? BatchID { get; set; }
        
        [ForeignKey("Serial")]
        public int? SerialID { get; set; }
        
        [ForeignKey("StorageLocation")]
        public int LocationID { get; set; }
        
        public int QuantityChanged { get; set; }
        public AdjustmentType AdjustmentType { get; set; }
        public string Reason { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        [ForeignKey("ApprovedByUser")]
        public int? ApprovedBy { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        public AdjustmentStatus Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Batch Batch { get; set; }
        public virtual Serial Serial { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual User ApprovedByUser { get; set; }
    }
}



