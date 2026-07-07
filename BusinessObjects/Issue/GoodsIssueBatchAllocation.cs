using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Stock;

namespace BusinessObjects.Issue
{
    public class GoodsIssueBatchAllocation
    {
        [Key]
        public int AllocationID { get; set; }

        [ForeignKey("GoodsIssueDetail")]
        public int IssueDetailID { get; set; }

        [ForeignKey("Batch")]
        public int? BatchID { get; set; }

        public int Quantity { get; set; }

        public virtual GoodsIssueDetail GoodsIssueDetail { get; set; }
        public virtual Batch Batch { get; set; }
    }
}
