using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Product;

namespace SmartStockClientRazorPage.Pages.Brand
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IEnumerable<BusinessObjects.Product.Brand> Brands { get; set; } = new List<BusinessObjects.Product.Brand>();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            try
            {
                var response = await client.GetAsync("api/Brands");
                if (response.IsSuccessStatusCode)
                {
                    Brands = await response.Content.ReadFromJsonAsync<IEnumerable<BusinessObjects.Product.Brand>>() 
                             ?? new List<BusinessObjects.Product.Brand>();
                }
            }
            catch (Exception)
            {
                // Ignore API offline during initialization
            }
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToPage();
            }

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");

            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            try
            {
                var response = await client.DeleteAsync($"api/Brands/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Xóa thương hiệu thành công!";
                }
                else
                {
                    string errorMsg = "Không thể xóa thương hiệu này (có thể do đang chứa sản phẩm).";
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
                    TempData["ErrorMessage"] = errorMsg;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa thương hiệu: " + ex.Message;
            }

            return RedirectToPage();
        }
    }
}
