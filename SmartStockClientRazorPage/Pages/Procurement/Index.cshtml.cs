using System;
using System.Collections.Generic;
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
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public List<GoodsReceiptListViewModel> GoodsReceipts { get; set; } = new();
        public bool IsAdmin { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/"); // Unified API port 7207

            try
            {
                var response = await client.GetAsync("api/GoodsReceipts");
                Console.WriteLine($"[DEBUG] GET api/GoodsReceipts status: {response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var rawJson = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[DEBUG] GET api/GoodsReceipts JSON: {rawJson}");
                    GoodsReceipts = System.Text.Json.JsonSerializer.Deserialize<List<GoodsReceiptListViewModel>>(rawJson, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<GoodsReceiptListViewModel>();
                    Console.WriteLine($"[DEBUG] Deserialized receipts count: {GoodsReceipts.Count}");
                }
                else
                {
                    var errContent = await response.Content.ReadAsStringAsync();
                    Console.Error.WriteLine($"[DEBUG] GET api/GoodsReceipts failed: {response.StatusCode}, Content: {errContent}");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error in GoodsReceipt Index: " + ex.ToString());
            }

            IsAdmin = User.IsInRole("Admin") || User.IsInRole("Manager");
            ViewData["IsAdmin"] = IsAdmin;

            return Page();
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
                    return Content(content, "application/json");
                }

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi kết nối API: " + ex.Message });
            }
        }
    }
}

