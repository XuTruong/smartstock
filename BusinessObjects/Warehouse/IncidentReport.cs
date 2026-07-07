using BusinessObjects.Warehouse.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Identity;
using BusinessObjects.Product;

namespace BusinessObjects.Warehouse
{
    public class IncidentReport : BaseEntity
    {
        [Key]
        public int IncidentID { get; set; }

        [ForeignKey("ReportedByUser")]
        public int ReportedBy { get; set; }

        [ForeignKey("Warehouse")]
        public int WarehouseID { get; set; }

        [ForeignKey("StorageLocation")]
        public int? LocationID { get; set; }

        [ForeignKey("ProductVariant")]
        public int? VariantID { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Severity { get; set; }
        public IncidentStatus Status { get; set; }
        
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual User ReportedByUser { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual ProductVariant ProductVariant { get; set; }
    }
}
