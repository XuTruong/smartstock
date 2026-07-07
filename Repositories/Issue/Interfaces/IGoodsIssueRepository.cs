using System.Collections.Generic;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Issue;

namespace Repositories.Issue.Interfaces
{
    public interface IGoodsIssueRepository : IGenericRepository<GoodsIssue>
    {
        void UpdateWithDetails(GoodsIssue issue, List<GoodsIssueDetail> newDetails);
    }
}