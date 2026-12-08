
using EduHub.Application;
using EduHub.Application.Abstractions;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHub.Infrastructure.Services.P2;
using EduHubAPI.Common;
using EduHubAPI.Filters;
using EduHubAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi;

namespace EduHubAPI;

/// <summary>
/// Application entry point.
/// </summary>
public partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services
            .AddApplication()
            .AddCoursesModule()
            .AddEnrollmentModule(builder.Configuration)
            .AddLearningModule()
            .AddAuthModule()
            .AddAiModule()
            .AddAdminModule()
            .AddRateLimiting();

        // Person 2 services.
        builder.Services.AddP2Module(builder.Configuration);

        DbSeeder.Register(builder.Services);
        AiDevSeeder.Register(builder.Services);

        builder.Services.AddHttpContextAccessor();
        builder.Services.TryAddScoped<ICurrentUserService, CurrentUserService>();

        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<INotificationQueryService, NotificationQueryService>();

        builder.Services.AddControllers(options =>
            options.Filters.Add<ValidationFilter>());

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

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
        });

        var app = builder.Build();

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
