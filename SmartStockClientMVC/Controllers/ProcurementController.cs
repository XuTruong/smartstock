using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using SmartStockClientMVC.Models.Procurement;

using Microsoft.AspNetCore.Authorization;

namespace SmartStockClientMVC.Controllers
{
    [Authorize]
    [Route("[controller]")]
    public class ProcurementController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProcurementController()
        {
            _httpClient = new HttpClient();
            // Đặt base address trỏ tới SmartStockWebAPI
            _httpClient.BaseAddress = new System.Uri("http://localhost:5153/");
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/GoodsReceipts");
            var list = new List<GoodsReceiptListViewModel>();

            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadFromJsonAsync<List<GoodsReceiptListViewModel>>() ?? new List<GoodsReceiptListViewModel>();
            }

            ViewBag.IsAdmin = User.IsInRole("Admin") || User.IsInRole("Manager");

            return View(list);
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"api/GoodsReceipts/{id}");
            if (response.IsSuccessStatusCode)
            {
                var detail = await response.Content.ReadFromJsonAsync<GoodsReceiptDetailViewModel>();
                return View(detail);
            }

            return RedirectToAction("Index");
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            // Tải dữ liệu cho các Dropdowns
            var suppliersResponse = await _httpClient.GetAsync("api/Suppliers");
            if (suppliersResponse.IsSuccessStatusCode)
            {
                ViewBag.Suppliers = await suppliersResponse.Content.ReadFromJsonAsync<List<SupplierLookupViewModel>>();
            }

            var warehousesResponse = await _httpClient.GetAsync("api/Warehouses");
            if (warehousesResponse.IsSuccessStatusCode)
            {
                ViewBag.Warehouses = await warehousesResponse.Content.ReadFromJsonAsync<List<WarehouseLookupViewModel>>();
            }

            var productsResponse = await _httpClient.GetAsync("api/Products");
            if (productsResponse.IsSuccessStatusCode)
            {
                ViewBag.Products = await productsResponse.Content.ReadFromJsonAsync<List<ProductLookupViewModel>>();
            }

            var unitsResponse = await _httpClient.GetAsync("api/Units");
            if (unitsResponse.IsSuccessStatusCode)
            {
                ViewBag.Units = await unitsResponse.Content.ReadFromJsonAsync<List<UnitLookupViewModel>>();
            }

            var locationsResponse = await _httpClient.GetAsync("api/StorageLocations");
            if (locationsResponse.IsSuccessStatusCode)
            {
                ViewBag.StorageLocations = await locationsResponse.Content.ReadFromJsonAsync<List<StorageLocationLookupViewModel>>();
            }

            var usersResponse = await _httpClient.GetAsync("api/Users");
            if (usersResponse.IsSuccessStatusCode)
            {
                ViewBag.Users = await usersResponse.Content.ReadFromJsonAsync<List<UserLookupViewModel>>();
            }

            return View();
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] GoodsReceiptCreateViewModel model)
        {
            if (model == null || model.Items == null || model.Items.Count == 0)
            {
                return Json(new { success = false, message = "Dữ liệu phiếu nhập hoặc danh sách hàng hóa không hợp lệ." });
            }

            var response = await _httpClient.PostAsJsonAsync("api/GoodsReceipts", model);
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, redirectUrl = Url.Action("Index") });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = "Lỗi khi tạo phiếu: " + error });
            }
        }

        [HttpPost("SubmitForApproval/{id}")]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            var response = await _httpClient.PostAsync($"api/GoodsReceipts/{id}/submit", null);
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = "Không thể gửi duyệt phiếu: " + error });
            }
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            // Tải thông tin chi tiết phiếu hiện tại
            var response = await _httpClient.GetAsync($"api/GoodsReceipts/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var detail = await response.Content.ReadFromJsonAsync<GoodsReceiptDetailViewModel>();
            if (detail == null || detail.Status != "DRAFT")
            {
                // Chỉ cho phép chỉnh sửa phiếu ở trạng thái DRAFT
                return RedirectToAction("Index");
            }

            // Tải dữ liệu cho các Dropdowns
            var suppliersResponse = await _httpClient.GetAsync("api/Suppliers");
            if (suppliersResponse.IsSuccessStatusCode)
            {
                ViewBag.Suppliers = await suppliersResponse.Content.ReadFromJsonAsync<List<SupplierLookupViewModel>>();
            }

            var warehousesResponse = await _httpClient.GetAsync("api/Warehouses");
            if (warehousesResponse.IsSuccessStatusCode)
            {
                ViewBag.Warehouses = await warehousesResponse.Content.ReadFromJsonAsync<List<WarehouseLookupViewModel>>();
            }

            var productsResponse = await _httpClient.GetAsync("api/Products");
            if (productsResponse.IsSuccessStatusCode)
            {
                ViewBag.Products = await productsResponse.Content.ReadFromJsonAsync<List<ProductLookupViewModel>>();
            }

            var unitsResponse = await _httpClient.GetAsync("api/Units");
            if (unitsResponse.IsSuccessStatusCode)
            {
                ViewBag.Units = await unitsResponse.Content.ReadFromJsonAsync<List<UnitLookupViewModel>>();
            }

            var locationsResponse = await _httpClient.GetAsync("api/StorageLocations");
            if (locationsResponse.IsSuccessStatusCode)
            {
                ViewBag.StorageLocations = await locationsResponse.Content.ReadFromJsonAsync<List<StorageLocationLookupViewModel>>();
            }

            var usersResponse = await _httpClient.GetAsync("api/Users");
            if (usersResponse.IsSuccessStatusCode)
            {
                ViewBag.Users = await usersResponse.Content.ReadFromJsonAsync<List<UserLookupViewModel>>();
            }

            return View(detail);
        }

        [HttpPost("Edit/{id}")]
        public async Task<IActionResult> Edit(int id, [FromBody] GoodsReceiptCreateViewModel model)
        {
            if (model == null || model.Items == null || model.Items.Count == 0)
            {
                return Json(new { success = false, message = "Dữ liệu phiếu nhập hoặc danh sách hàng hóa không hợp lệ." });
            }

            var response = await _httpClient.PutAsJsonAsync($"api/GoodsReceipts/{id}", model);
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, redirectUrl = Url.Action("Details", new { id = id }) });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = "Lỗi khi cập nhật phiếu: " + error });
            }
        }
        [HttpPost("ChangeStatus")]
        public async Task<IActionResult> ChangeStatus([FromQuery] int id, [FromQuery] string actionType)
        {
            var url = $"api/GoodsReceipts/{id}/{actionType}";
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                _httpClient.DefaultRequestHeaders.Remove("Cookie");
                _httpClient.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }
            var response = await _httpClient.PostAsync(url, null);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Content(content, "application/json");
            }

            return StatusCode((int)response.StatusCode, content);
        }
    }
}
