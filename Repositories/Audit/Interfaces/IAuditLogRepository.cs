using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Audit;

namespace Repositories.Audit.Interfaces
{
    public interface IAuditLogRepository : IGenericRepository<AuditLog>
    {
    }
}