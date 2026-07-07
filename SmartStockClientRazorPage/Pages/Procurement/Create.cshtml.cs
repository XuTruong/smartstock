using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockClientRazorPage.Models.Procurement;

namespace SmartStockClientRazorPage.Pages.Procurement
{
    [Authorize]
    [IgnoreAntiforgeryToken]
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/"); // Unified API port 7207

            try
            {
                var suppliersResponse = await client.GetAsync("api/Suppliers");
                if (suppliersResponse.IsSuccessStatusCode)
                {
                    var allSuppliers = await suppliersResponse.Content.ReadFromJsonAsync<List<BusinessObjects.Product.Supplier>>();
                    ViewData["Suppliers"] = allSuppliers?
                        .Where(s => s.Status == BusinessObjects.Product.Enums.SupplierStatus.ACTIVE)
                        .Select(s => new SupplierLookupViewModel { SupplierID = s.SupplierID, SupplierName = s.SupplierName })
                        .ToList();
                }

                var warehousesResponse = await client.GetAsync("api/Warehouses");
                if (warehousesResponse.IsSuccessStatusCode)
                {
                    var allWarehouses = await warehousesResponse.Content.ReadFromJsonAsync<List<BusinessObjects.Warehouse.Warehouse>>();
                    ViewData["Warehouses"] = allWarehouses?
                        .Where(w => w.Status == BusinessObjects.Warehouse.Enums.WarehouseStatus.ACTIVE)
                        .Select(w => new WarehouseLookupViewModel { WarehouseID = w.WarehouseID, WarehouseName = w.WarehouseName })
                        .ToList();
                }

                var variantsResponse = await client.GetAsync("api/ProductVariants");
                if (variantsResponse.IsSuccessStatusCode)
                {
                    ViewData["ProductVariants"] = await variantsResponse.Content.ReadFromJsonAsync<List<ProductVariantLookupViewModel>>();
                }

                var unitsResponse = await client.GetAsync("api/Units/lookup");
                if (unitsResponse.IsSuccessStatusCode)
                {
                    ViewData["Units"] = await unitsResponse.Content.ReadFromJsonAsync<List<UnitLookupViewModel>>();
                }

                var locationsResponse = await client.GetAsync("api/StorageLocations/lookup");
                if (locationsResponse.IsSuccessStatusCode)
                {
                    ViewData["StorageLocations"] = await locationsResponse.Content.ReadFromJsonAsync<List<StorageLocationLookupViewModel>>();
                }

                var usersResponse = await client.GetAsync("api/Users/approvers");
                if (usersResponse.IsSuccessStatusCode)
                {
                    ViewData["Users"] = await usersResponse.Content.ReadFromJsonAsync<List<UserLookupViewModel>>();
                }
            }
            catch (Exception)
            {
                // Ignore API connection issues for stability
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] GoodsReceiptCreateViewModel model)
        {
            if (model == null || model.Items == null || model.Items.Count == 0)
            {
                return new JsonResult(new { success = false, message = "Dữ liệu phiếu nhập hoặc danh sách hàng hóa không hợp lệ." });
            }

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7207/"); // Unified API port 7207

            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            try
            {
                var response = await client.PostAsJsonAsync("api/GoodsReceipts", model);
                if (response.IsSuccessStatusCode)
                {
                    return new JsonResult(new { success = true, redirectUrl = "/Procurement/Index" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errorObj = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonNode>(error);
                        if (errorObj != null)
                        {
                            if (errorObj["message"] != null)
                            {
                                error = errorObj["message"].ToString();
                            }
                            else if (errorObj["Message"] != null)
                            {
                                error = errorObj["Message"].ToString();
                            }
                        }
                    }
                    catch {}
                    return new JsonResult(new { success = false, message = "Lỗi khi tạo phiếu: " + error });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
