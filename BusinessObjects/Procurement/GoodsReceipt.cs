using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Identity;
using BusinessObjects.Product;
using BusinessObjects.Procurement.Enums;

namespace BusinessObjects.Procurement
{
    public class GoodsReceipt : BaseEntity
    {
        [Key]
        public int ReceiptID { get; set; }
        
        [ForeignKey("Supplier")]
        public int SupplierID { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        [ForeignKey("ApprovedByUser")]
        public int? ApprovedBy { get; set; }
        
        [Required]
        public string ReceiptCode { get; set; }
        public DateTime ReceiptDate { get; set; }
        public ReceiptStatus Status { get; set; }
        public string Note { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public virtual Supplier Supplier { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual User ApprovedByUser { get; set; }
        
        public virtual ICollection<GoodsReceiptDetail> Details { get; set; }
    }
}
