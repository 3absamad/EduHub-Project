using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using EduHub.Infrastructure.Services.Ai;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

/// <summary>Dependency injection registrations for AI study assistant and support chatbot services.</summary>
public static class AiModuleExtensions
{
    /// <summary>Registers the Gemini AI client, AI study service, and support document service.</summary>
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