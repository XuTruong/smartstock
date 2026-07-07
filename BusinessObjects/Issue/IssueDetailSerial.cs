using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Base;
using BusinessObjects.Stock;

namespace BusinessObjects.Issue
{
    public class IssueDetailSerial : BaseEntity
    {
        [Key]
        public int IssueDetailSerialID { get; set; }
        
        [ForeignKey("GoodsIssueDetail")]
        public int IssueDetailID { get; set; }
        
        [ForeignKey("Serial")]
        public int SerialID { get; set; }

        public virtual GoodsIssueDetail GoodsIssueDetail { get; set; }
        public virtual Serial Serial { get; set; }
    }
}
