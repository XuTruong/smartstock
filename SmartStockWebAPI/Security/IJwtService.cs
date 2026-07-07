using SmartStockWebAPI.DTOs.Auth;

namespace SmartStockWebAPI.Security
{
    public interface IJwtService
    {
        string GenerateToken(UserResponseDTO user);
    }
}
