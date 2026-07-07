using Microsoft.AspNetCore.DataProtection;

namespace SmartStockClientMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container and prevent WebAPI controllers from being discovered in MVC
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.ResponseCacheAttribute
                {
                    NoStore = true,
                    Location = Microsoft.AspNetCore.Mvc.ResponseCacheLocation.None
                });
            })
                .ConfigureApplicationPartManager(manager =>
                {
                    var webApiPart = manager.ApplicationParts.FirstOrDefault(p => p.Name == "SmartStockWebAPI");
                    if (webApiPart != null)
                    {
                        manager.ApplicationParts.Remove(webApiPart);
                    }
                });

            // Share DataProtection keys between MVC and WebAPI so cookies can be shared
            builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new System.IO.DirectoryInfo(@"C:\SmartStockKeys\"))
                .SetApplicationName("SmartStockApp");

            builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                });

            builder.Services.AddHttpClient();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
