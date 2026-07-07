using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Inventory.Enums;
using BusinessObjects.Warehouse;
using BusinessObjects.Identity;

namespace BusinessObjects.Inventory
{
    public class InventoryCountSession : BaseEntity
    {
        [Key]
        public int SessionID { get; set; }
        
        [ForeignKey("Warehouse")]
        public int WarehouseID { get; set; }
        
        public string SessionCode { get; set; } = "";
        
        public CountType CountType { get; set; }
        public InventoryCountStatus Status { get; set; }
        public string Description { get; set; }
        
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        public DateTime CountDate { get; set; }
        public string? Note { get; set; }
        public string? RejectReason { get; set; }
        
        [ForeignKey("UpdatedByUser")]
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        [ForeignKey("PostedByUser")]
        public int? PostedBy { get; set; }
        public DateTime? PostedAt { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        [ForeignKey("AssignedUser")]
        public int? AssignedTo { get; set; }
        
        public DateTime? CreatedAt { get; set; }

        public virtual BusinessObjects.Warehouse.Warehouse Warehouse { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual User? UpdatedByUser { get; set; }
        public virtual User? PostedByUser { get; set; }
        public virtual User? AssignedUser { get; set; }
        
        public virtual ICollection<InventoryCountDetail> Details { get; set; }
    }
}
