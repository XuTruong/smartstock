namespace SmartStockWebAPI.DTOs.Auth
{
    public class ChangePasswordRequestDTO
    {
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
