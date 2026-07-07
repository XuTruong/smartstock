using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockWebAPI.DTOs.Issue;

namespace SmartStockClientRazorPage.Pages.Issue
{
    [Authorize]
    [IgnoreAntiforgeryToken]
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public bool IsAdmin { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            IsAdmin = User.IsInRole("Admin") || User.IsInRole("Manager");
            
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            try
            {
                var variantsResponse = await client.GetAsync("api/ProductVariants");
                if (variantsResponse.IsSuccessStatusCode)
                {
                    ViewData["ProductVariants"] = await variantsResponse.Content.ReadAsStringAsync(); // Store as JSON string for easy parsing in frontend
                }
            }
            catch {}
            
            return Page();
        }

        public async Task<IActionResult> OnGetGetLocationsForProductAsync(int productId)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            var url = $"https://localhost:7207/api/StockBalances/by-product/{productId}";
            try
            {
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi kết nối API: " + ex.Message });
            }
        }

        public async Task<IActionResult> OnGetCheckSerialAsync(string serial)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            // Lấy thông tin Serial từ OData
            var url = $"https://localhost:7207/api/Serials?$filter=SerialNumber eq '{serial}' and Status eq 'AVAILABLE'";
            try
            {
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi kết nối API: " + ex.Message });
            }
        }

        public async Task<IActionResult> OnPostAsync([FromBody] GoodsIssueCreateDTO request)
        {
            if (request == null)
            {
                return BadRequest("Dữ liệu yêu cầu xuất kho không hợp lệ.");
            }

            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            try
            {
                var response = await client.PostAsJsonAsync("https://localhost:7207/api/goods-issues", request);
                var content = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}

