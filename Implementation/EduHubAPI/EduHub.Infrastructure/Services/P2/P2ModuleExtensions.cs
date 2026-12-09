using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services.P2;
/// <summary>
/// Registers the Person 2 application services and blob storage dependencies.
/// </summary>
public static class P2ModuleExtensions
{
    /// <summary>
    /// Adds Person 2 services and binds Azure Blob Storage configuration.
    /// </summary>
    public static IServiceCollection AddP2Module(this IServiceCollection services,IConfiguration configuration)
    {
        services.Configure<BlobOptions>(configuration.GetSection(BlobOptions.SectionName));
        services.AddSingleton<IBlobStorage,AzureBlobStorage>();
        services.AddScoped<IVideoService,VideoService>();
        services.AddScoped<IReviewService,ReviewService>();
        services.AddScoped<
    EduHub.Application.Services.IAnalyticsService,
    AnalyticsService>();

        services.AddScoped<
            EduHub.Application.Services.IAnnouncementService,
            AnnouncementService>();
        services.AddScoped<IProfileService,ProfileService>();
        return services;
    }
}
