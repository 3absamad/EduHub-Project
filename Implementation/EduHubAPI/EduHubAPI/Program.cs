
using System;
using System.Reflection;
using EduHub.Application;
using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.PDF;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHub.Infrastructure.Services.P2;
using EduHub.Infrastructure.Storage;
using EduHubAPI.Common;
using EduHubAPI.Filters;
using EduHubAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi;
using Serilog;

namespace EduHubAPI;

/// <summary>
/// Entry point class for the EduHub REST API host.
/// </summary>
public partial class Program
{
    /// <summary>
    /// Configures and runs the EduHub Web API application.
    /// </summary>
    /// <param name="args">Command-line arguments passed to the application.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Serilog
        builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));

        // Database
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

        // Application Modules
        builder.Services
            .AddApplication()
            .AddCoursesModule()
            .AddEnrollmentModule(builder.Configuration)
            .AddLearningModule()
            .AddAuthModule()
            .AddAiModule()
            .AddAdminModule()
            .AddRateLimiting();

        // Person 2 services
        builder.Services.AddP2Module(builder.Configuration);

        // Seeders
        DbSeeder.Register(builder.Services);
        AiDevSeeder.Register(builder.Services);

        // Current User
        builder.Services.AddHttpContextAccessor();
        builder.Services.TryAddScoped<ICurrentUserService,
            EduHubAPI.Services.CurrentUserService>();

        // Progress, Notes and Bookmarks
        builder.Services.AddScoped<IProgressService, ProgressService>();
        builder.Services.AddScoped<INoteService, NoteService>();
        builder.Services.AddScoped<IBookmarkService, BookmarkService>();

        // Certificate PDF and Storage
        builder.Services.AddScoped<IPdfGenerator, QuestPdfGenerator>();
        builder.Services.AddScoped<ICertificateFileStorage, LocalCertificateFileStorage>();

        // Categories - Person 1
        builder.Services.AddScoped<ICategoryService, CategoryService>();

        // Notifications
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<INotificationQueryService, NotificationQueryService>();

        // Controllers and Validation
        builder.Services.AddControllers(options =>
            options.Filters.Add<ValidationFilter>());

        builder.Services.AddEndpointsApiExplorer();

        // Swagger
        builder.Services.AddSwaggerGen(options =>
        {
            var xmlFile =
                $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

            var xmlPath = Path.Combine(
                AppContext.BaseDirectory,
                xmlFile);

            options.IncludeXmlComments(xmlPath);

            options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token."
                });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer", document)] = []
                });
        });

        // CORS
        var allowedOrigins = builder.Configuration
            .GetSection("AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Frontend", policy =>
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        var app = builder.Build();

        app.UseSerilogRequestLogging();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("Frontend");
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.MapGet("/health", () => Results.Ok("Healthy"))
           .WithName("HealthCheck")
           .WithTags("Health");

        app.Run();
    }
}
