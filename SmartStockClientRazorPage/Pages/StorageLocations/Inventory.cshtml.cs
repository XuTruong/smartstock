using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.StorageLocations
{
    [Authorize]
    public class InventoryModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public InventoryModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string StorageLocationJson { get; set; } = "{}";
        public int Id { get; set; }

        private HttpClient GetClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }
            return client;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            ViewData["ActivePage"] = "StorageLocation";
            Id = id;

            var client = GetClient();
            try
            {
                var response = await client.GetAsync($"api/StorageLocations/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        StorageLocationJson = dataProp.ToString();
                    }
                }
                else
                {
                    return RedirectToPage("/StorageLocations/Index");
                }
            }
            catch (Exception)
            {
                // Ignore API offline during compilation
            }

            return Page();
        }
    }
}
