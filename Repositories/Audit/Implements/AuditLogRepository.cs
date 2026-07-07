using Repositories.Audit.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Audit;
using BusinessObjects.Audit;

namespace Repositories.Audit.Implements
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call AuditLogDAO.Instance
    }
}