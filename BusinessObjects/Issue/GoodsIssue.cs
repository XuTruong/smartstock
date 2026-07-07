using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Identity;
using BusinessObjects.Issue.Enums;

namespace BusinessObjects.Issue
{
    public class GoodsIssue : BaseEntity
    {
        [Key]
        public int IssueID { get; set; }
        
        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }
        
        [ForeignKey("ApprovedByUser")]
        public int? ApprovedBy { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        
        [Required]
        public string IssueCode { get; set; }
        public DateTime IssueDate { get; set; }
        public string ReceiverName { get; set; }
        public string Reason { get; set; }
        
        public IssueStatus Status { get; set; }

        public decimal TotalAmount { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual User CreatedByUser { get; set; }
        public virtual User ApprovedByUser { get; set; }
        
        public virtual ICollection<GoodsIssueDetail> Details { get; set; }
    }
}
