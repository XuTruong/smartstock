using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock;
using BusinessObjects.Product;
using BusinessObjects.Warehouse;

namespace BusinessObjects.Issue
{
    public class GoodsIssueDetail : BaseEntity
    {
        [Key]
        public int IssueDetailID { get; set; }
        
        [NotMapped]
        public int? TempBatchID { get; set; }
        
        [NotMapped]
        public List<string> TempSerialCodes { get; set; }
        

        
        [ForeignKey("GoodsIssue")]
        public int IssueID { get; set; }
        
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


        public virtual GoodsIssue GoodsIssue { get; set; }
        public virtual ProductVariant ProductVariant { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual Unit Unit { get; set; }
        
        public virtual ICollection<IssueDetailSerial> Serials { get; set; }
        public virtual ICollection<GoodsIssueBatchAllocation> Allocations { get; set; }
    }
}



