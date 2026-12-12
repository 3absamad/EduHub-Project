
using EduHub.Web;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EduHub.Web;

/// <summary>Entry point and host configuration for the EduHub MVC web application.</summary>
public class Program
{
    /// <summary>Configures services, middleware, and runs the web application.</summary>
    /// <param name="args">Command-line arguments.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();
        builder.Services.AddHttpContextAccessor();

        // Main API Client
        builder.Services.AddHttpClient<ApiClient>(client =>
        {
            var baseUrl = builder.Configuration["Api:BaseUrl"];

            client.BaseAddress = new Uri(baseUrl!);
        });

        // Shared API Client for Categories and Authentication
        builder.Services.AddHttpClient("EduHubApi", client =>
        {
            var baseUrl = builder.Configuration["Api:BaseUrl"];

            client.BaseAddress = new Uri(baseUrl!);
        });

        builder.Services.AddScoped<ApiClientCategories>();
        builder.Services.AddScoped<AuthApiClient>();

        // Session
        builder.Services.AddDistributedMemoryCache();

        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        // Cookie Authentication
        builder.Services.AddScoped<AuthCookieEvents>();

        builder.Services
            .AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "eduhub.auth";
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(15);
                options.SlidingExpiration = false;
                options.EventsType = typeof(AuthCookieEvents);
            });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/ServerError");
            app.UseHsts();
        }

        // 404 / 403 / 5xx without a body -> friendly pages (re-executed, so the URL does not change)
        app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}");

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseSession();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
