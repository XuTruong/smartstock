using BusinessObjects.Identity.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Inventory;
using BusinessObjects.Warehouse;

namespace BusinessObjects.Identity
{
    public class User : BaseEntity
    {
        [Key]
        public int UserID { get; set; }
        
        [ForeignKey("Role")]
        public int RoleID { get; set; }
        
        public string FullName { get; set; }
        
        [Required]
        public string Email { get; set; }
        
        public string PasswordHash { get; set; }
        public string? AvatarUrl { get; set; }
        public string Phone { get; set; }
        public UserStatus Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual Role Role { get; set; }
        
        [InverseProperty("User")]
        public virtual ICollection<UserDevice> UserDevices { get; set; }
        
        [InverseProperty("User")]
        public virtual ICollection<Notification> Notifications { get; set; }
        
        [InverseProperty("ReportedByUser")]
        public virtual ICollection<IncidentReport> IncidentReports { get; set; }
        
        [InverseProperty("AssignedUser")]
        public virtual ICollection<InventoryCountSession> AssignedSessions { get; set; }
    }
}
