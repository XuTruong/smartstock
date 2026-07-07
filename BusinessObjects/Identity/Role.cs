using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Base;

namespace BusinessObjects.Identity
{
    public class Role : BaseEntity
    {
        [Key]
        public int RoleID { get; set; }
        
        [Required]
        public string RoleName { get; set; }
        public string Description { get; set; }

        public virtual ICollection<User> Users { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
