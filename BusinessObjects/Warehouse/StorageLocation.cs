using BusinessObjects.Warehouse.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;

namespace BusinessObjects.Warehouse
{
    public class StorageLocation : BaseEntity
    {
        [Key]
        public int LocationID { get; set; }
        
        [ForeignKey("Warehouse")]
        public int WarehouseID { get; set; }
        
        public string Zone { get; set; }
        public string Rack { get; set; }
        public string Shelf { get; set; }
        public string Bin { get; set; }
        
        [Required]
        public string LocationCode { get; set; }
        public StorageLocationStatus Status { get; set; }

        public virtual Warehouse Warehouse { get; set; }
    }
}
