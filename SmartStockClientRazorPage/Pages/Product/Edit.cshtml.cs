using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockWebAPI.DTOs.Product.Request;
using System.Text.Json;

namespace SmartStockClientRazorPage.Pages.Product
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public string ProductJson { get; set; } = "{}";
        public string CategoriesJson { get; set; } = "[]";
        public string BrandsJson { get; set; } = "[]";
        public string UnitsJson { get; set; } = "[]";
        public bool HasTransactions { get; set; } = false;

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

                // Fetch Units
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

                // Fetch Product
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

                // Check transactions for TrackingMethod disable block
                using var db = new DataAccessLayer.SmartStockContext();
                var variantIds = db.ProductVariants
                    .Where(v => v.ProductID == id)
                    .Select(v => v.VariantID)
                    .ToList();

                if (variantIds.Count > 0)
                {
                    var hasMovements = db.StockMovements.Any(m => variantIds.Contains(m.VariantID));
                    var hasBalances = db.StockBalances.Any(b => variantIds.Contains(b.VariantID) && b.Quantity > 0);
                    HasTransactions = hasMovements || hasBalances;
                }
            }
            catch (Exception)
            {
                // Ignore API offline issues during compilation
            }

            return Page();
        }

        public async Task<IActionResult> OnPostEditProductAsync(int id, [FromBody] ProductUpdateDTO dto)
        {
            var client = GetClient();
            try
            {
                var response = await client.PutAsJsonAsync($"api/Products/{id}", dto);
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
