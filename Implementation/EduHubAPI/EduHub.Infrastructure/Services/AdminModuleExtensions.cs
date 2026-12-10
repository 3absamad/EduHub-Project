using EduHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

/// <summary>Registers services for admin user and settings management.</summary>
public static class AdminModuleExtensions
{
    /// <summary>Registers admin user and platform settings services.</summary>
    public static IServiceCollection AddAdminModule(this IServiceCollection services)
    {
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<ISettingsService, SettingsService>();
        return services;
    }
}