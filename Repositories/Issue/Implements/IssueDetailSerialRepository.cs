using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Issue;
using BusinessObjects.Issue;
using Repositories.Issue.Interfaces;

namespace Repositories.Issue.Implements
{
    public class IssueDetailSerialRepository : GenericRepository<IssueDetailSerial>, IIssueDetailSerialRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call IssueDetailSerialDAO.Instance
    }
}