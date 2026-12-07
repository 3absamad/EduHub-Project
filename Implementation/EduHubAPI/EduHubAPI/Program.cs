using EduHub.Application;
using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHubAPI.Common;
using EduHubAPI.Filters;
using EduHubAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi;

namespace EduHubAPI
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    public partial class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services
                .AddApplication()
                .AddCoursesModule()
                .AddLearningModule()
                .AddAuthModule()
                .AddAiModule()
                .AddRateLimiting();
            DbSeeder.Register(builder.Services);
            AiDevSeeder.Register(builder.Services);

            builder.Services.AddHttpContextAccessor();
            builder.Services.TryAddScoped<ICurrentUserService, CurrentUserService>();

            // Person 5 (Notifications / Announcements)
            // Person 5 (Notifications / Announcements / Analytics)
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<INotificationQueryService, NotificationQueryService>();
            builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

            // Person 2 (Admin Users / Settings)
            builder.Services.AddScoped<IAdminUserService, AdminUserService>();
            builder.Services.AddScoped<ISettingsService, SettingsService>();
            builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>());

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token. Swagger will add the Bearer prefix."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseRateLimiter();
            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}