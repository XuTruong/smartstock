using Repositories.Issue.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Issue;
using BusinessObjects.Issue;

namespace Repositories.Issue.Implements
{
    public class GoodsIssueDetailRepository : GenericRepository<GoodsIssueDetail>, IGoodsIssueDetailRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call GoodsIssueDetailDAO.Instance
    }
}