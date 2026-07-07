using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockWebAPI.DTOs.Warehouse;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.StorageLocations
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string ActiveWarehousesJson { get; set; } = "[]";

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

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["ActivePage"] = "StorageLocation";
            var client = GetClient();
            try
            {
                var response = await client.GetAsync("api/StorageLocations/warehouses/active");
                if (response.IsSuccessStatusCode)
                {
                    var whBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(whBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        ActiveWarehousesJson = dataProp.ToString() ?? "[]";
                    }
                }
            }
            catch (Exception)
            {
                // Ignore API offline during compilation
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] StorageLocationCreateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PostAsJsonAsync("api/StorageLocations", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    return new JsonResult(result);
                }
                var errorContent = await response.Content.ReadAsStringAsync();
                return BadRequest(errorContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
