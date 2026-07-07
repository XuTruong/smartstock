using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Identity;

namespace Services.Identity.Interfaces
{
    public interface IRolePermissionService : IGenericService<RolePermission>
    {
        void UpdateRolePermissions(int roleId, List<int> permissionIds);
    }
}