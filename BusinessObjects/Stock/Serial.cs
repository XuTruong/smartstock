using BusinessObjects.Product;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock.Enums;
using BusinessObjects.Warehouse;

namespace BusinessObjects.Stock
{
    public class Serial : BaseEntity
    {
        [Key]
        public int SerialID { get; set; }
        
        [ForeignKey("ProductVariant")]
        public int VariantID { get; set; }
        
        [ForeignKey("Batch")]
        public int? BatchID { get; set; }
        
        [Required]
        public string SerialNumber { get; set; }
        
        public DateTime? ReceivedDate { get; set; }
        public SerialStatus Status { get; set; }

        [ForeignKey("Location")]
        public int? LocationID { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }
        public virtual Batch Batch { get; set; }
        public virtual StorageLocation Location { get; set; }
    }
}



