using Microsoft.Extensions.Logging;
using Services.Identity.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Identity.Interfaces;
using BusinessObjects.Identity;

namespace Services.Identity.Implements
{
    public class RolePermissionService : GenericService<RolePermission>, IRolePermissionService
    {
        private readonly IRolePermissionRepository _repository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPermissionRepository _permissionRepository;

        public RolePermissionService(
            IRolePermissionRepository repository, 
            IRoleRepository roleRepository,
            IPermissionRepository permissionRepository,
            ILogger<RolePermissionService> logger) : base(repository, logger)
        {
            _repository = repository;
            _roleRepository = roleRepository;
            _permissionRepository = permissionRepository;
        }

        public void UpdateRolePermissions(int roleId, List<int> permissionIds)
        {
            var roleExists = _roleRepository.GetAll().Any(r => r.RoleID == roleId);
            if (!roleExists) throw new BusinessObjects.Exceptions.BusinessException(BusinessObjects.Constants.BusinessMessages.ROLE_NOT_FOUND);

            var validPermissionsCount = _permissionRepository.GetAll().Count(p => permissionIds.Contains(p.PermissionID));
            if (validPermissionsCount != permissionIds.Count)
            {
                throw new BusinessObjects.Exceptions.BusinessException(BusinessObjects.Constants.BusinessMessages.PERMISSION_NOT_FOUND);
            }

            var existingPermissions = _repository.GetAll().Where(rp => rp.RoleID == roleId).ToList();
            foreach (var rp in existingPermissions)
            {
                _repository.Delete(rp.RolePermissionID);
            }

            foreach (var permId in permissionIds)
            {
                _repository.Add(new RolePermission
                {
                    RoleID = roleId,
                    PermissionID = permId
                });
            }
        }
    }
}