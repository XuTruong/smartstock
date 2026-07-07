using BusinessObjects.Product;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock;
using BusinessObjects.Warehouse;
using BusinessObjects.Identity;

namespace BusinessObjects.Inventory
{
    public class InventoryCountDetail : BaseEntity
    {
        [Key]
        public int CountDetailID { get; set; }
        
        [ForeignKey("InventoryCountSession")]
        public int SessionID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Batch")]
        public int? BatchID { get; set; }
        
        [ForeignKey("Serial")]
        public int? SerialID { get; set; }
        
        [ForeignKey("StorageLocation")]
        public int LocationID { get; set; }
        
        public int SystemQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public int DifferenceQuantity { get; set; }
        
        public int Variance { get; set; }
        public string? VarianceReason { get; set; }
        
        [ForeignKey("CountedByUser")]
        public int CountedBy { get; set; }
        
        public string Note { get; set; }
        public string ImageUrl { get; set; }

        public virtual InventoryCountSession InventoryCountSession { get; set; }
        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Batch Batch { get; set; }
        public virtual Serial Serial { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual User CountedByUser { get; set; }
        
        public virtual ICollection<InventoryCountEvidence> Evidences { get; set; } = new List<InventoryCountEvidence>();
    }
}



