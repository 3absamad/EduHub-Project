using Microsoft.Extensions.DependencyInjection;
using FluentValidation;


namespace EduHub.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
        => services.AddValidatorsFromAssembly(typeof(ApplicationExtensions).Assembly);
}