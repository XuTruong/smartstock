using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartStockWebAPI.DTOs.Issue;
using System.Security.Claims;

namespace SmartStockClientMVC.Controllers
{
    [Authorize]
    [Route("[controller]")]
    public class IssueController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IssueController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            // Truyền Role xuống View để JS biết hiện/ẩn nút
            ViewBag.IsAdmin = User.IsInRole("Admin");
            ViewBag.CurrentUserId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            return View();
        }

        [HttpGet("GetIssuesData")]
        public async Task<IActionResult> GetIssuesData([FromQuery] string query = "")
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            // OData default route is usually /odata/GoodsIssues, but if controller has [Route("api/goods-issues")] it works there too.
            // Let's ensure query string is properly appended
            string url = $"https://localhost:7207/api/goods-issues" + (string.IsNullOrEmpty(query) ? "" : $"?{query}");
            if (Request.QueryString.HasValue) 
            {
                url = $"https://localhost:7207/api/goods-issues{Request.QueryString.Value}";
            }

            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Content(content, "application/json");
            }
            
            return StatusCode((int)response.StatusCode, content);
        }

        [HttpGet("GetIssueDetailData")]
        public async Task<IActionResult> GetIssueDetailData(int id)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var url = $"https://localhost:7207/api/goods-issues/{id}";
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Content(content, "application/json");
            }
            
            return StatusCode((int)response.StatusCode, content);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            ViewBag.IsAdmin = User.IsInRole("Admin") || User.IsInRole("Manager");
            return View();
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateIssue([FromBody]GoodsIssueCreateDTO request)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var response = await client.PostAsJsonAsync("https://localhost:7207/api/goods-issues", request);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Ok(content);
            }
            return StatusCode((int)response.StatusCode, content);
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var response = await client.GetAsync($"https://localhost:7207/api/goods-issues/{id}");
            if (response.IsSuccessStatusCode)
            {
                ViewBag.IssueId = id;
                ViewBag.IsAdmin = User.IsInRole("Admin");
                return View();
            }

            return RedirectToAction("Index");
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var response = await client.GetAsync($"https://localhost:7207/api/goods-issues/{id}");
            if (response.IsSuccessStatusCode)
            {
                ViewBag.IssueId = id;
                ViewBag.IsAdmin = User.IsInRole("Admin") || User.IsInRole("Manager");
                return View();
            }

            return RedirectToAction("Index");
        }

        [HttpPost("ChangeStatus")]
        public async Task<IActionResult> ChangeStatus(int id, string actionType)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var url = $"https://localhost:7207/api/goods-issues/{id}/{actionType}";
            var response = await client.PostAsync(url, null);

            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        [HttpPost("Update/{id}")]
        public async Task<IActionResult> UpdateIssue(int id, [FromBody] GoodsIssueUpdateDTO request)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var response = await client.PutAsJsonAsync($"https://localhost:7207/api/goods-issues/{id}", request);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Ok(content);
            }
            return StatusCode((int)response.StatusCode, content);
        }

        [HttpGet("GetLocationsForProduct")]
        public async Task<IActionResult> GetLocationsForProduct(int productId)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue(".AspNetCore.Cookies", out var cookieValue))
            {
                client.DefaultRequestHeaders.Add("Cookie", $".AspNetCore.Cookies={cookieValue}");
            }

            var url = $"https://localhost:7207/api/StockBalances/by-product/{productId}";
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Content(content, "application/json");
            }
            
            return StatusCode((int)response.StatusCode, content);
        }
    }
}
