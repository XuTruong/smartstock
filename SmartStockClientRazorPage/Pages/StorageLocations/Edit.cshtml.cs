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
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string StorageLocationJson { get; set; } = "{}";
        public string ActiveWarehousesJson { get; set; } = "[]";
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
                // Fetch storage location details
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

                // Fetch active warehouses
                var whResponse = await client.GetAsync("api/StorageLocations/warehouses/active");
                if (whResponse.IsSuccessStatusCode)
                {
                    var whBody = await whResponse.Content.ReadAsStringAsync();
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

        public async Task<IActionResult> OnPostAsync(int id, [FromBody] StorageLocationUpdateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PutAsJsonAsync($"api/StorageLocations/{id}", dto);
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
