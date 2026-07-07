using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Product;

namespace SmartStockClientRazorPage.Pages.Category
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
        public BusinessObjects.Product.Category Category { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            try
            {
                var response = await client.GetAsync($"api/Categorys/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Category = await response.Content.ReadFromJsonAsync<BusinessObjects.Product.Category>();
                }
            }
            catch (Exception)
            {
                // Ignore API offline during initialization
            }

            if (Category == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy danh mục yêu cầu.";
                return RedirectToPage("/Category/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Category.Products");
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");

            try
            {
                var response = await client.PutAsJsonAsync($"api/Categorys/{Category.CategoryID}", Category);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin danh mục thành công!";
                    return RedirectToPage("/Category/Index");
                }
                else
                {
                    string errorMsg = "Cập nhật danh mục thất bại.";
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
