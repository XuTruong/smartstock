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
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Id = id;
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
                    ViewData["ProductVariants"] = await variantsResponse.Content.ReadAsStringAsync();
                }
            }
            catch {}

            return Page();
        }

        public async Task<IActionResult> OnGetGetIssueDetailDataAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            var url = $"https://localhost:7207/api/goods-issues/{id}";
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

        public async Task<IActionResult> OnPostUpdateAsync(int id, [FromBody] GoodsIssueUpdateDTO request)
        {
            if (request == null)
            {
                return BadRequest("Dữ liệu cập nhật không hợp lệ.");
            }

            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            try
            {
                var response = await client.PutAsJsonAsync($"https://localhost:7207/api/goods-issues/{id}", request);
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

