using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockWebAPI.DTOs.Product;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.Unit
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string InitialUnitsJson { get; set; } = "[]";
        public int TotalCount { get; set; } = 0;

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

        public async Task<IActionResult> OnGetAsync([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            ViewData["ActivePage"] = "Unit";
            var client = GetClient();
            try
            {
                var response = await client.GetAsync($"api/Units?search={search}&page={page}&pageSize={pageSize}");
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        InitialUnitsJson = dataProp.GetProperty("items").ToString() ?? "[]";
                        TotalCount = dataProp.GetProperty("totalCount").GetInt32();
                    }
                }
            }
            catch (Exception)
            {
                // Ignore API offline during compilation or initial load
            }
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync([FromBody] UnitCreateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PostAsJsonAsync("api/Units", dto);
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

        public async Task<IActionResult> OnPostUpdateAsync(int id, [FromBody] UnitUpdateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PutAsJsonAsync($"api/Units/{id}", dto);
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

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var client = GetClient();
            try
            {
                var response = await client.DeleteAsync($"api/Units/{id}");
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
