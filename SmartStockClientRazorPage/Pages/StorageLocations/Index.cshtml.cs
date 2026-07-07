using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.StorageLocations
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string LocationsJson { get; set; } = "[]";
        public string ActiveWarehousesJson { get; set; } = "[]";
        public int TotalCount { get; set; } = 0;
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;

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

        public async Task<IActionResult> OnGetAsync(
            [FromQuery] string? search,
            [FromQuery] int? warehouseId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            ViewData["ActivePage"] = "StorageLocation";
            CurrentPage = page < 1 ? 1 : page;
            PageSize = pageSize < 1 ? 10 : pageSize;

            var client = GetClient();
            try
            {
                // Fetch storage locations
                var url = $"api/StorageLocations?search={Uri.EscapeDataString(search ?? "")}&warehouseId={warehouseId ?? 0}&page={CurrentPage}&pageSize={PageSize}";
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        LocationsJson = dataProp.GetProperty("items").ToString() ?? "[]";
                        TotalCount = dataProp.GetProperty("totalCount").GetInt32();
                    }
                }

                // Fetch active warehouses for filter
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
                // Ignore compilation load failures
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var client = GetClient();
            try
            {
                var response = await client.DeleteAsync($"api/StorageLocations/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }
                var errorContent = await response.Content.ReadAsStringAsync();
                return BadRequest(errorContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostToggleStatusAsync(int id, [FromBody] StatusModel model)
        {
            var client = GetClient();
            try
            {
                var response = await client.PatchAsJsonAsync($"api/StorageLocations/{id}/status", model);
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }
                var errorContent = await response.Content.ReadAsStringAsync();
                return BadRequest(errorContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public class StatusModel
        {
            public string Status { get; set; } = null!;
        }
    }
}
