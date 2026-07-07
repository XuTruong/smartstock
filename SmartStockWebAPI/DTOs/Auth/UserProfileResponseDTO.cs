namespace SmartStockWebAPI.DTOs.Auth
{
    public class UserProfileResponseDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? RoleName { get; set; }
        public string? AvatarUrl { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
