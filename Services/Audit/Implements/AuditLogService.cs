using Microsoft.Extensions.Logging;
using Services.Audit.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Audit.Interfaces;
using BusinessObjects.Audit;

namespace Services.Audit.Implements
{
    public class AuditLogService : GenericService<AuditLog>, IAuditLogService
    {
        private readonly IAuditLogRepository _repository;

        public AuditLogService(IAuditLogRepository repository, ILogger<AuditLogService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}