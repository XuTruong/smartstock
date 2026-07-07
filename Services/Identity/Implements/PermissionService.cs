using Microsoft.Extensions.Logging;
using Services.Identity.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Identity.Interfaces;
using BusinessObjects.Identity;

namespace Services.Identity.Implements
{
    public class PermissionService : GenericService<Permission>, IPermissionService
    {
        private readonly IPermissionRepository _repository;

        public PermissionService(IPermissionRepository repository, ILogger<PermissionService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}