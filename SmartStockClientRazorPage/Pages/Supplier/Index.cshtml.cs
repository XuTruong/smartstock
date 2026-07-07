using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObjects.Product;

namespace SmartStockClientRazorPage.Pages.Supplier
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IEnumerable<BusinessObjects.Product.Supplier> Suppliers { get; set; } = new List<BusinessObjects.Product.Supplier>();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/");
            try
            {
                var response = await client.GetAsync("api/Suppliers");
                if (response.IsSuccessStatusCode)
                {
                    Suppliers = await response.Content.ReadFromJsonAsync<IEnumerable<BusinessObjects.Product.Supplier>>() 
                                 ?? new List<BusinessObjects.Product.Supplier>();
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
                var response = await client.DeleteAsync($"api/Suppliers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Xóa nhà cung cấp thành công!";
                }
                else
                {
                    string errorMsg = "Không thể xóa nhà cung cấp này (có thể do đang có phiếu nhập).";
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
                TempData["ErrorMessage"] = "Lỗi khi xóa nhà cung cấp: " + ex.Message;
            }

            return RedirectToPage();
        }
    }
}
