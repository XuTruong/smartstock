using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Issue;

namespace DataAccessLayer.Issue
{
    public class GoodsIssueDAO : GenericDAO<GoodsIssue>
    {
        public static void UpdateWithDetails(GoodsIssue issue, List<GoodsIssueDetail> newDetails)
        {
            using var context = new SmartStockContext();
            var issueDb = context.GoodsIssues.Include(i => i.Details).ThenInclude(d => d.Serials).FirstOrDefault(i => i.IssueID == issue.IssueID);
            if (issueDb != null)
            {
                issueDb.IssueDate = issue.IssueDate;
                issueDb.ReceiverName = issue.ReceiverName;
                issueDb.Reason = issue.Reason;
                issueDb.Status = issue.Status;

                foreach (var detail in issueDb.Details)
                {
                    if (detail.Serials != null && detail.Serials.Any())
                    {
                        context.RemoveRange(detail.Serials);
                    }
                }

                context.GoodsIssueDetails.RemoveRange(issueDb.Details);
                context.GoodsIssueDetails.AddRange(newDetails);

                context.SaveChanges();
            }
        }
    }
}
