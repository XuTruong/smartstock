using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockWebAPI.DTOs.Product;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.Product
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public string ProductJson { get; set; } = "{}";
        public string UnitsJson { get; set; } = "[]";
        public string StockBalancesJson { get; set; } = "[]";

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
            Id = id;
            ViewData["ActivePage"] = "Product";
            var client = GetClient();

            try
            {
                // Fetch Product details including related Category, Brand, BaseUnit, and variants
                var prodRes = await client.GetAsync($"api/Products/{id}");
                if (prodRes.IsSuccessStatusCode)
                {
                    var responseBody = await prodRes.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        ProductJson = dataProp.ToString();
                    }
                }

                // Fetch all Units for Unit conversion dropdown
                var unitRes = await client.GetAsync("api/Units?pageSize=100");
                if (unitRes.IsSuccessStatusCode)
                {
                    var responseBody = await unitRes.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataProp))
                    {
                        UnitsJson = dataProp.GetProperty("items").ToString() ?? "[]";
                    }
                }

                // Fetch Stock Balances (To display locations and stock levels)
                var stockRes = await client.GetAsync("api/StockBalances");
                if (stockRes.IsSuccessStatusCode)
                {
                    StockBalancesJson = await stockRes.Content.ReadAsStringAsync();
                }
            }
            catch (Exception)
            {
                // Ignore API offline during compilation
            }

            return Page();
        }

        // ================== VARIANT HANDLERS ==================
        public async Task<IActionResult> OnPostCreateVariantAsync([FromBody] ProductVariantCreateDTO dto, [FromQuery] int productId)
        {
            var client = GetClient();
            try
            {
                var response = await client.PostAsJsonAsync($"api/ProductVariants?productId={productId}", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    return new JsonResult(result);
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostUpdateVariantAsync(int variantId, [FromBody] ProductVariantUpdateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PutAsJsonAsync($"api/ProductVariants/{variantId}", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    return new JsonResult(result);
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostDeleteVariantAsync(int variantId)
        {
            var client = GetClient();
            try
            {
                var response = await client.DeleteAsync($"api/ProductVariants/{variantId}");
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

        // ================== CONVERSION HANDLERS ==================
        public async Task<IActionResult> OnPostCreateConversionAsync([FromBody] ProductUnitCreateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PostAsJsonAsync("api/ProductUnits", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    return new JsonResult(result);
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostUpdateConversionAsync(int conversionId, [FromBody] ProductUnitUpdateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PutAsJsonAsync($"api/ProductUnits/{conversionId}", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    return new JsonResult(result);
                }
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostDeleteConversionAsync(int conversionId)
        {
            var client = GetClient();
            try
            {
                var response = await client.DeleteAsync($"api/ProductUnits/{conversionId}");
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

        public async Task<IActionResult> OnGetVariantConversionsAsync(int variantId)
        {
            var client = GetClient();
            try
            {
                var response = await client.GetAsync($"api/ProductUnits/variant/{variantId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // Image upload directly to Cloudinary via backend proxy
        public async Task<IActionResult> OnPostUploadImageAsync(IFormFile file)
        {
            var client = GetClient();
            try
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = file.OpenReadStream();
                content.Add(new StreamContent(fileStream), "file", file.FileName);

                var response = await client.PostAsync("api/cloudinary/upload", content);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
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
