using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockClientRazorPage.Models.Procurement;

namespace SmartStockClientRazorPage.Pages.Procurement
{
    [Authorize]
    [IgnoreAntiforgeryToken]
    public class DetailsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public GoodsReceiptDetailViewModel Detail { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/"); // Unified API port 7207

            try
            {
                var response = await client.GetAsync($"api/GoodsReceipts/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Detail = await response.Content.ReadFromJsonAsync<GoodsReceiptDetailViewModel>();
                }
            }
            catch (Exception)
            {
                // Handle or ignore connection issues
            }

            if (Detail == null)
            {
                return RedirectToPage("/Procurement/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSubmitForApprovalAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");

            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            try
            {
                var response = await client.PostAsync($"api/GoodsReceipts/{id}/submit", null);
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errorObj = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonNode>(error);
                        if (errorObj != null && errorObj["message"] != null)
                        {
                            error = errorObj["message"].ToString();
                        }
                    }
                    catch {}
                    return new JsonResult(new { success = false, message = "Không thể gửi duyệt phiếu: " + error });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
        public async Task<IActionResult> OnPostChangeStatusAsync([FromQuery] int id, [FromQuery] string actionType)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");

            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            var url = $"api/GoodsReceipts/{id}/{actionType}";
            try
            {
                var response = await client.PostAsync(url, null);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }

                try
                {
                    var errorObj = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonNode>(content);
                    if (errorObj != null && errorObj["message"] != null)
                    {
                        content = errorObj["message"].ToString();
                    }
                }
                catch {}
                return new JsonResult(new { success = false, message = content });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "Lỗi kết nối API: " + ex.Message });
            }
        }
    }
}
