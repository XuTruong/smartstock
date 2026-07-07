using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Identity;

namespace BusinessObjects.Audit
{
    public class AuditLog : BaseEntity
    {
        [Key]
        public int AuditLogID { get; set; }
        
        [ForeignKey("User")]
        public int UserID { get; set; }
        
        public string ActionType { get; set; }
        public string EntityName { get; set; }
        public int EntityID { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string IPAddress { get; set; }

        public virtual User User { get; set; }
    }
}
