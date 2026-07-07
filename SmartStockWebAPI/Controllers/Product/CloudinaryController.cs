using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartStockWebAPI.Services.Interfaces;
using SmartStockWebAPI.Common.Responses;
using System;
using System.Threading.Tasks;

namespace SmartStockWebAPI.Controllers.Product
{
    [ApiController]
    [Route("api/[controller]")]
    public class CloudinaryController : ControllerBase
    {
        private readonly ICloudinaryService _cloudinaryService;

        public CloudinaryController(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Vui lòng chọn file để tải lên."));
            }

            try
            {
                var url = await _cloudinaryService.UploadImageAsync(file);
                return Ok(new { url = url });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail(500, $"Lỗi upload: {ex.Message}"));
            }
        }
    }
}
