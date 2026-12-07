using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using EduHub.Infrastructure.Services.Ai;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

public static class AiModuleExtensions
{
    public static IServiceCollection AddAiModule(this IServiceCollection services)
    {
        services.AddHttpClient<IAiClient, GeminiClient>((sp, c) =>
        {
            c.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            var seconds = sp.GetRequiredService<IConfiguration>()["Ai:TimeoutSeconds"];
            c.Timeout = TimeSpan.FromSeconds(int.TryParse(seconds, out var s) ? s : 30);
        });
        services.AddScoped<IAiService, AiService>();
        services.AddScoped<ISupportDocumentService, SupportDocumentService>();
        return services;
    }
}