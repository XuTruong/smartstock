using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.Product
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public string ProductsJson { get; set; } = "[]";
        public string CategoriesJson { get; set; } = "[]";
        public string BrandsJson { get; set; } = "[]";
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

        public async Task<IActionResult> OnGetAsync(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int? brandId,
            [FromQuery] string? trackingMethod,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            ViewData["ActivePage"] = "Product";
            var client = GetClient();

            try
            {
                // Fetch Categories
                var catRes = await client.GetAsync("api/Categorys");
                if (catRes.IsSuccessStatusCode)
                {
                    CategoriesJson = await catRes.Content.ReadAsStringAsync();
                }

                // Fetch Brands
                var brandRes = await client.GetAsync("api/Brands");
                if (brandRes.IsSuccessStatusCode)
                {
                    BrandsJson = await brandRes.Content.ReadAsStringAsync();
                }

                // Fetch Products
                string trackingQuery = !string.IsNullOrEmpty(trackingMethod) ? $"&trackingMethod={trackingMethod}" : "";
                var prodRes = await client.GetAsync($"api/Products?search={search}&categoryId={categoryId}&brandId={brandId}{trackingQuery}&page={page}&pageSize={pageSize}");
                if (prodRes.IsSuccessStatusCode)
                {
                    var responseBody = await prodRes.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        ProductsJson = dataProp.GetProperty("items").ToString() ?? "[]";
                        TotalCount = dataProp.GetProperty("totalCount").GetInt32();
                    }
                }
            }
            catch (Exception)
            {
                // Ignore API offline issues during compilation or initial startup
            }

            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int id, [FromQuery] int status)
        {
            var client = GetClient();
            try
            {
                var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
                var response = await client.PatchAsync($"api/Products/{id}/status?status={status}", content);
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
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
                var response = await client.DeleteAsync($"api/Products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true });
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
