namespace SmartStockWebAPI.DTOs.Identity
{
    public class UserUpdateDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public int Status { get; set; } = 1; // 1: ACTIVE, 2: LOCKED
    }
}
