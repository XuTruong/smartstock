using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;

namespace SmartStockClientMVC.Controllers
{
    [Authorize]
    [Route("[controller]")]
    public class ProductController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProductController()
        {
            _httpClient = new HttpClient();
            // Đặt base address trỏ tới SmartStockWebAPI
            _httpClient.BaseAddress = new System.Uri("https://localhost:7207/");
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            // Demo gọi OData Endpoint (Lọc sản phẩm trạng thái Active, xếp theo tên)
            var response = await _httpClient.GetAsync("odata/Products?$filter=Status eq 'Active'&$orderby=ProductName");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                ViewBag.ODataResult = content; // Chỉ truyền string JSON mẫu qua View
            }

            return View();
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(object dummyData)
        {
            // Dummy method để minh họa gọi API tạo Product
            // Trong thực tế sẽ nhận DTO từ View
            var demoDto = new {
                ProductName = "Sản phẩm test",
                SKU = "TEST-001",
                CategoryID = 1,
                BaseUnitID = 1
            };

            var response = await _httpClient.PostAsJsonAsync("api/Products", demoDto);
            if (!response.IsSuccessStatusCode)
            {
                // Xử lý Validation Error (400 Bad Request)
                var errorContent = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = "Lỗi xác thực: " + errorContent;
                return View();
            }

            TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
            return RedirectToAction("Index");
        }
    }
}
