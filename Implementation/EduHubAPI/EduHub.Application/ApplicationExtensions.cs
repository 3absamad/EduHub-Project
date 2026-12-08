using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace EduHub.Application;

/// <summary>Application layer service registrations.</summary>
public static class ApplicationExtensions
{
    /// <summary>Registers all FluentValidation validators from the Application assembly.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
        => services.AddValidatorsFromAssembly(typeof(ApplicationExtensions).Assembly);
}
