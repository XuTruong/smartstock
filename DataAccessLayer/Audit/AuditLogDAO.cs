using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Audit;

namespace DataAccessLayer.Audit
{
    public class AuditLogDAO : GenericDAO<AuditLog>
    {
    }
}
