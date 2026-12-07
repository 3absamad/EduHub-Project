using EduHub.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EduHub.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddHttpClient<ApiClient>(c =>
                c.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!));

            builder.Services.AddScoped<AuthCookieEvents>();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(o =>
                {
                    o.Cookie.Name = "eduhub.auth";
                    o.LoginPath = "/Account/Login";
                    o.AccessDeniedPath = "/Account/AccessDenied";
                    o.ExpireTimeSpan = TimeSpan.FromDays(15);
                    o.SlidingExpiration = false;
                    o.EventsType = typeof(AuthCookieEvents);
                });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
            app.Run();
        }
    }
}
