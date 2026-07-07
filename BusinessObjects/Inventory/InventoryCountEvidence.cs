using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Identity;

namespace BusinessObjects.Inventory
{
    public class InventoryCountEvidence : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("InventoryCountDetail")]
        public int CountDetailID { get; set; }
        
        [Required]
        public string ImageUrl { get; set; }
        
        public string? Description { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public virtual InventoryCountDetail InventoryCountDetail { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}
