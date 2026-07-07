using BusinessObjects.Warehouse.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Warehouse
{
    public class Warehouse : BaseEntity
    {
        [Key]
        public int WarehouseID { get; set; }
        
        [Required]
        public string WarehouseName { get; set; }
        public string Address { get; set; }
        public WarehouseStatus Status { get; set; }

        public virtual ICollection<StorageLocation> StorageLocations { get; set; }
    }
}
