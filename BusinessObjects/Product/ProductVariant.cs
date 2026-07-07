using BusinessObjects.Product.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock;
using BusinessObjects.Procurement;
using BusinessObjects.Issue;
using BusinessObjects.Inventory;
using BusinessObjects.Adjustment;

namespace BusinessObjects.Product
{
    public class ProductVariant : BaseEntity
    {
        [Key]
        public int VariantID { get; set; }
        
        [ForeignKey("Product")]
        public int ProductID { get; set; }
        
        public string VariantName { get; set; }
        public string SKU { get; set; }
        public string Barcode { get; set; }
        public int MinimumStockLevel { get; set; }
        public decimal CostPrice { get; set; }
        public string ImageUrl { get; set; }
        public ProductVariantStatus Status { get; set; }

        public virtual Product Product { get; set; }
        
        public virtual ICollection<ProductUnit> ProductUnits { get; set; }
        public virtual ICollection<Batch> Batches { get; set; }
        public virtual ICollection<Serial> Serials { get; set; }
        public virtual ICollection<StockBalance> StockBalances { get; set; }
        public virtual ICollection<StockMovement> StockMovements { get; set; }
        public virtual ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; }
        public virtual ICollection<GoodsIssueDetail> GoodsIssueDetails { get; set; }
        public virtual ICollection<InventoryCountDetail> InventoryCountDetails { get; set; }
        public virtual ICollection<StockAdjustment> StockAdjustments { get; set; }
    }
}
