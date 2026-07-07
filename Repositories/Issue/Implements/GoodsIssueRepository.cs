using Repositories.Issue.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Issue.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Issue;
using BusinessObjects.Issue;

namespace Repositories.Issue.Implements
{
    public class GoodsIssueRepository : GenericRepository<GoodsIssue>, IGoodsIssueRepository
    {
        public void UpdateWithDetails(GoodsIssue issue, List<GoodsIssueDetail> newDetails)
        {
            GoodsIssueDAO.UpdateWithDetails(issue, newDetails);
        }
    }
}