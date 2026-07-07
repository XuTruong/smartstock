using BusinessObjects.Product.Enums;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Product
{
    public class Supplier : BaseEntity
    {
        [Key]
        public int SupplierID { get; set; }
        
        [Required]
        public string SupplierName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public SupplierStatus Status { get; set; }
    }
}
