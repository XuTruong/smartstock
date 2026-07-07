using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Identity
{
    public class RoleCreateDTO
    {
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<int>? PermissionIds { get; set; }
    }
}
