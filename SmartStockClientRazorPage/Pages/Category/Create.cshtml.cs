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
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public BusinessObjects.Product.Category Category { get; set; }

        public void OnGet()
        {
            Category = new BusinessObjects.Product.Category();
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
                var response = await client.PostAsJsonAsync("api/Categorys", Category);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Thêm danh mục mới thành công!";
                    return RedirectToPage("/Category/Index");
                }
                else
                {
                    string errorMsg = "Thêm danh mục thất bại.";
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
