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
    public class RoleService : GenericService<Role>, IRoleService
    {
        private readonly IRoleRepository _repository;
        private readonly IPermissionRepository _permissionRepository;
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public RoleService(
            IRoleRepository repository, 
            IPermissionRepository permissionRepository, 
            IRolePermissionRepository rolePermissionRepository, 
            ILogger<RoleService> logger) : base(repository, logger)
        {
            _repository = repository;
            _permissionRepository = permissionRepository;
            _rolePermissionRepository = rolePermissionRepository;
        }

        public void CreateRoleWithPermissions(string roleName, string? description, List<int>? permissionIds)
        {
            var roleExists = _repository.GetAll().Any(r => r.RoleName == roleName);
            if (roleExists) throw new BusinessObjects.Exceptions.BusinessException(BusinessObjects.Constants.BusinessMessages.ROLE_NAME_EXISTS);

            if (permissionIds != null && permissionIds.Count > 0)
            {
                var validPermissionsCount = _permissionRepository.GetAll().Count(p => permissionIds.Contains(p.PermissionID));
                if (validPermissionsCount != permissionIds.Count)
                {
                    throw new BusinessObjects.Exceptions.BusinessException(BusinessObjects.Constants.BusinessMessages.PERMISSION_NOT_FOUND);
                }
            }

            var newRole = new Role
            {
                RoleName = roleName,
                Description = description
            };

            _repository.Add(newRole);

            if (permissionIds != null && permissionIds.Count > 0)
            {
                // Note: newRole.RoleID is populated because GenericDAO.Add calls SaveChanges() internally.
                foreach (var permId in permissionIds)
                {
                    _rolePermissionRepository.Add(new RolePermission
                    {
                        RoleID = newRole.RoleID,
                        PermissionID = permId
                    });
                }
            }
        }
    }
}