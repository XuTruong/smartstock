using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SmartStockWebAPI.Services.Interfaces
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }
}
