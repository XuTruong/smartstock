using System.Collections.Generic;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Issue;

namespace Services.Issue.Interfaces
{
    public interface IGoodsIssueService : IGenericService<GoodsIssue>
    {
        void UpdateWithDetails(GoodsIssue issue, List<GoodsIssueDetail> newDetails);
        int CreateIssue<TDto>(TDto issueDto, int userId, string role);
        void UpdateIssue<TDto>(int id, TDto issueUpdateDto, int userId, string role);
        void SubmitIssue(int id, int userId);
        void ApproveIssue(int id, int userId);
        void CancelIssue(int id, int userId);
        void RejectIssue(int id, string reason, int userId);
        void PostIssue(int id, int userId);
    }
}