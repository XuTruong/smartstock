using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Identity
{
    public class UserListResponseDTO
    {
        [Key]
        public int UserID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
        public int? RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Status { get; set; } = 1;
        public DateTime? CreatedAt { get; set; }
    }
}
