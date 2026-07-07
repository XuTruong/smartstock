namespace SmartStockWebAPI.DTOs.Identity
{
    public class UserCreateDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
    }
}
