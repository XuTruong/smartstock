using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SmartStockClientRazorPage.Pages.Issue
{
    [Authorize]
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public bool IsAdmin { get; set; }
        public string CurrentUserId { get; set; }

        public void OnGet()
        {
            IsAdmin = User.IsInRole("Admin");
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public async Task<IActionResult> OnGetGetIssuesDataAsync()
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            var queryString = Request.QueryString.Value ?? "";
            // Strip the handler parameter so it doesn't get forwarded to the Web API
            queryString = Regex.Replace(queryString, @"[?&]handler=[^&]*", "");
            if (queryString.StartsWith("&"))
            {
                queryString = "?" + queryString.Substring(1);
            }
            if (!queryString.StartsWith("?") && !string.IsNullOrEmpty(queryString))
            {
                queryString = "?" + queryString;
            }

            string url = $"https://localhost:7207/api/goods-issues{queryString}";
            try
            {
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return Content(content, "application/json");
                }
                
                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi kết nối API: " + ex.Message });
            }
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int id, string actionType)
        {
            var client = _httpClientFactory.CreateClient();
            if (Request.Cookies.TryGetValue("jwt_token", out var token)) { client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); }

            var url = $"https://localhost:7207/api/goods-issues/{id}/{actionType}";
            try
            {
                var response = await client.PostAsync(url, null);
                var content = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}

