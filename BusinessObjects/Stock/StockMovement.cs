using BusinessObjects.Product;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock.Enums;
using BusinessObjects.Warehouse;
using BusinessObjects.Identity;

namespace BusinessObjects.Stock
{
    public class StockMovement : BaseEntity
    {
        [Key]
        public int MovementID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Batch")]
        public int? BatchID { get; set; }
        
        [ForeignKey("Serial")]
        public int? SerialID { get; set; }
        
        public MovementType MovementType { get; set; }
        public ReferenceType ReferenceType { get; set; }
        public int ReferenceID { get; set; }
        
        public int Quantity { get; set; }
        public string Remark { get; set; }
        
        public int? QuantityBefore { get; set; }
        public int? QuantityAfter { get; set; }
        public int? Variance { get; set; }
        public string ReferenceCode { get; set; }
        
        [ForeignKey("FromStorageLocation")]
        public int? FromLocationID { get; set; }
        
        [ForeignKey("ToStorageLocation")]
        public int? ToLocationID { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        public DateTime? CreatedAt { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Batch? Batch { get; set; }
        public virtual Serial? Serial { get; set; }
        public virtual StorageLocation? FromStorageLocation { get; set; }
        public virtual StorageLocation? ToStorageLocation { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}



