using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Identity
{
    public class RolePermissionsUpdateDTO
    {
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
