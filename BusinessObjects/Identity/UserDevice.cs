using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;

namespace BusinessObjects.Identity
{
    public class UserDevice : BaseEntity
    {
        [Key]
        public int DeviceID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }

        public string DeviceToken { get; set; }
        public string DeviceType { get; set; }
        public DateTime? LastActive { get; set; }

        public virtual User User { get; set; }
    }
}
