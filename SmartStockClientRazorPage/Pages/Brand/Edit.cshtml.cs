using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Product;

namespace SmartStockClientRazorPage.Pages.Brand
{
    [Authorize(Roles = "Admin,Manager")]
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public BusinessObjects.Product.Brand Brand { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            try
            {
                var response = await client.GetAsync($"api/Brands/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Brand = await response.Content.ReadFromJsonAsync<BusinessObjects.Product.Brand>();
                }
            }
            catch (Exception)
            {
                // Ignore API offline during initialization
            }

            if (Brand == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thương hiệu yêu cầu.";
                return RedirectToPage("/Brand/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Brand.Products");
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");

            try
            {
                var response = await client.PutAsJsonAsync($"api/Brands/{Brand.BrandID}", Brand);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin thương hiệu thành công!";
                    return RedirectToPage("/Brand/Index");
                }
                else
                {
                    string errorMsg = "Cập nhật thương hiệu thất bại.";
                    try
                    {
                        var errorObj = await response.Content.ReadFromJsonAsync<System.Text.Json.Nodes.JsonNode>();
                        if (errorObj != null)
                        {
                            if (errorObj["message"] != null)
                            {
                                errorMsg = errorObj["message"].ToString();
                            }
                            else if (errorObj["Message"] != null)
                            {
                                errorMsg = errorObj["Message"].ToString();
                            }
                        }
                    }
                    catch { }
                    ModelState.AddModelError(string.Empty, errorMsg);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Lỗi kết nối: " + ex.Message);
            }

            return Page();
        }
    }
}
