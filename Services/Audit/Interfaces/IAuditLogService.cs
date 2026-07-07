using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Audit;

namespace Services.Audit.Interfaces
{
    public interface IAuditLogService : IGenericService<AuditLog>
    {
    }
}