using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EduHub.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EduHub.Infrastructure.Services.Ai;

/// <summary>Provides Google Gemini text generation through HTTP.</summary>
/// <param name="http">The configured HTTP client.</param>
/// <param name="config">The application configuration.</param>
/// <param name="logger">The client logger.</param>
public sealed class GeminiClient(HttpClient http, IConfiguration config, ILogger<GeminiClient> logger) : IAiClient
{
    /// <inheritdoc />
    public async Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct)
    {
        var key = config["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
        {
            logger.LogWarning("Ai:ApiKey is empty, so Gemini is NOT being called (using the built-in fallback).");
            return null;
        }

        var model = config["Ai:Model"] ?? "gemini-3.5-flash-lite";
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{model}:generateContent")
            {
                Content = JsonContent.Create(new
                {
                    systemInstruction = new { parts = new[] { new { text = system } } },
                    contents = new[] { new { role = "user", parts = new[] { new { text = prompt } } } },
                    generationConfig = new { temperature = 0.2, maxOutputTokens = 1024 }
                })
            };
            req.Headers.Add("x-goog-api-key", key);

            using var res = await http.SendAsync(req, ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                logger.LogWarning("Gemini returned {Status} for model {Model}: {Body}",
                    (int)res.StatusCode, model, TextTools.Shorten(body, 400));
                return null;
            }

            var json = await res.Content.ReadFromJsonAsync<JsonElement>(ct);
            if (!json.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                return null;
            if (!candidates[0].TryGetProperty("content", out var content) ||
                !content.TryGetProperty("parts", out var parts))
                return null;

            var sb = new StringBuilder();
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True) continue;
                if (part.TryGetProperty("text", out var text)) sb.Append(text.GetString());
            }

            var reply = sb.ToString().Trim();
            return reply.Length == 0 ? null : reply;
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("Gemini call failed ({Reason}); using the built-in fallback.", e.Message);
            return null;
        }
    }
}
