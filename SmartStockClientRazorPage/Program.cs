using Microsoft.AspNetCore.DataProtection;

namespace SmartStockClientRazorPage
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                    options.Events.OnValidatePrincipal = context =>
                    {
                        var jwtToken = context.Request.Cookies["jwt_token"];
                        if (string.IsNullOrEmpty(jwtToken))
                        {
                            context.RejectPrincipal();
                            return Task.CompletedTask;
                        }

                        try
                        {
                            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                            var token = handler.ReadJwtToken(jwtToken);
                            if (token.ValidTo < DateTime.UtcNow)
                            {
                                context.RejectPrincipal();
                            }
                        }
                        catch
                        {
                            // If token is tampered/invalid format
                            context.RejectPrincipal();
                        }

                        return Task.CompletedTask;
                    };
                });

            builder.Services.AddHttpClient();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
