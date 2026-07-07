namespace SmartStockWebAPI.DTOs.Auth
{
    public class UserResponseDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Token { get; set; }
    }
}
