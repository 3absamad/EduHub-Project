
using System.Reflection;
using EduHub.Application.Abstractions;
using EduHub.Application.Persistence;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHub.Infrastructure.PDF;
using EduHub.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Serilog;

namespace EduHubAPI
{
    /// <summary>
    /// Main entry point for the EduHub API application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Configures and starts the web application.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));

            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

            builder.Services.AddScoped<IProgressService, ProgressService>();
            builder.Services.AddScoped<INoteService, NoteService>();
            builder.Services.AddScoped<IBookmarkService, BookmarkService>();

            // Quiz Service
            builder.Services.AddScoped<IQuizService, QuizService>();

            // Certificate Services
            builder.Services.AddScoped<IPdfGenerator, QuestPdfGenerator>();
            builder.Services.AddScoped<ICertificateFileStorage, LocalCertificateFileStorage>();
            builder.Services.AddScoped<ICertificateService, CertificateService>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token."
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
            });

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
            app.UseCors("Frontend");
            app.UseAuthorization();
            app.MapControllers();

            app.MapGet("/health", () => Results.Ok("Healthy"))
               .WithName("HealthCheck")
               .WithTags("Health");

            app.Run();
        }
    }
}
