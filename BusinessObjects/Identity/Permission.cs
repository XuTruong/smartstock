using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Identity
{
    public class Permission : BaseEntity
    {
        [Key]
        public int PermissionID { get; set; }
        
        [Required]
        public string PermissionName { get; set; }
        public string Description { get; set; }

        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
