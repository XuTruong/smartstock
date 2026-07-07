namespace SmartStockWebAPI.DTOs.Auth
{
    public class UpdateProfileRequestDTO
    {
        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
    }
}
