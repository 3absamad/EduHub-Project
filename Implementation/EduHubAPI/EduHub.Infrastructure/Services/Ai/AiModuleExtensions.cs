using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using EduHub.Infrastructure.Services.Ai;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

/// <summary>Dependency injection registrations for AI study assistant and support chatbot services.</summary>
public static class AiModuleExtensions
{
    /// <summary>
    /// Registers the AI client (Gemini by default, or any OpenAI-compatible provider when
    /// <c>Ai:Provider</c> is <c>OpenAI</c>), the AI study service, and the support document service.
    /// </summary>
    public static IServiceCollection AddAiModule(this IServiceCollection services)
    {
        services.AddHttpClient<GeminiClient>((sp, c) =>
        {
            c.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            c.Timeout = TimeSpan.FromSeconds(Seconds(sp));
        });

        services.AddHttpClient<OpenAiCompatibleClient>((sp, c) =>
        {
            var baseUrl = sp.GetRequiredService<IConfiguration>()["Ai:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = "https://api.groq.com/openai/v1/";
            c.BaseAddress = new Uri(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/");
            c.Timeout = TimeSpan.FromSeconds(Seconds(sp));
        });

        // The provider is picked from configuration when the client is first needed.
        services.AddScoped<IAiClient>(sp =>
            string.Equals(sp.GetRequiredService<IConfiguration>()["Ai:Provider"], "OpenAI", StringComparison.OrdinalIgnoreCase)
                ? sp.GetRequiredService<OpenAiCompatibleClient>()
                : sp.GetRequiredService<GeminiClient>());

        services.AddScoped<IAiService, AiService>();
        services.AddScoped<ISupportDocumentService, SupportDocumentService>();
        return services;
    }

    private static int Seconds(IServiceProvider sp) =>
        int.TryParse(sp.GetRequiredService<IConfiguration>()["Ai:TimeoutSeconds"], out var s) && s > 0 ? s : 30;
}
