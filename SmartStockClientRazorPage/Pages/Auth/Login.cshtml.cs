using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStockClientRazorPage.Models.Procurement; // For ApiResponse DTO structure

namespace SmartStockClientRazorPage.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin") || User.IsInRole("Manager")) return RedirectToPage("/Home/AdminDashboard");
                return RedirectToPage("/Home/EmployeeDashboard");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ thông tin!";
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            var loginData = new { Email = Email, Password = Password };

            try
            {
                // Port 7207 is SmartStockWebAPI
                var response = await client.PostAsJsonAsync("https://localhost:7207/api/auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<UserResponseDTO>>();
                    var user = apiResponse.Data;

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Name, user.FullName ?? ""),
                        new Claim(ClaimTypes.Role, user.RoleName ?? "")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties { IsPersistent = true };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                    // Save the JWT token in a cookie that Javascript can read (HttpOnly = false)
                    if (!string.IsNullOrEmpty(user.Token))
                    {
                        Response.Cookies.Append("jwt_token", user.Token, new Microsoft.AspNetCore.Http.CookieOptions
                        {
                            HttpOnly = false,
                            Secure = true, // Should be true in production (HTTPS)
                            Expires = DateTime.UtcNow.AddMinutes(1440)
                        });
                    }

                    if (user.RoleName == "Admin" || user.RoleName == "Manager") return RedirectToPage("/Home/AdminDashboard");
                    return RedirectToPage("/Home/EmployeeDashboard");
                }
            }
            catch (Exception)
            {
                ErrorMessage = "Không thể kết nối đến máy chủ API!";
                return Page();
            }

            ErrorMessage = "Sai tài khoản hoặc mật khẩu!";
            return Page();
        }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class UserResponseDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Token { get; set; }
    }
}
