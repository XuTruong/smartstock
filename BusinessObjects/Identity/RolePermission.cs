using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;

namespace BusinessObjects.Identity
{
    public class RolePermission : BaseEntity
    {
        [Key]
        public int RolePermissionID { get; set; }
        
        [ForeignKey("Role")]
        public int RoleID { get; set; }
        
        [ForeignKey("Permission")]
        public int PermissionID { get; set; }

        public virtual Role Role { get; set; }
        public virtual Permission Permission { get; set; }
    }
}
