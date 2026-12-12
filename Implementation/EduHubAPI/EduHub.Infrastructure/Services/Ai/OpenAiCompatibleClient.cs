using EduHub.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace EduHub.Infrastructure.Services.Ai;

/// <summary>
/// Talks to any OpenAI-compatible chat endpoint (Groq, OpenRouter, Cerebras, Mistral, ...).
/// Switch provider by changing Ai:BaseUrl / Ai:Model / Ai:ApiKey only - no code change.
/// </summary>
public sealed class OpenAiCompatibleClient(HttpClient http, IConfiguration config, ILogger<OpenAiCompatibleClient> logger) : IAiClient
{
    private const int MaxAttempts = 3;

    /// <inheritdoc />
    public async Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct)
    {
        var key = config["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
        {
            logger.LogError("Ai:ApiKey is empty - the AI provider cannot be called.");
            return null;
        }

        var model = config["Ai:Model"] ?? "openai/gpt-oss-120b";
        var maxTokens = int.TryParse(config["Ai:MaxOutputTokens"], out var m) ? m : 2048;

        var body = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["temperature"] = 0.2,
            ["max_tokens"] = maxTokens,
            ["messages"] = new object[]
            {
                new { role = "system", content = system },
                new { role = "user", content = prompt }
            }
        };

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, "chat/completions") { Content = JsonContent.Create(body) };
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);

                using var res = await http.SendAsync(req, ct);
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadFromJsonAsync<JsonElement>(ct);
                    var text = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()?.Trim();
                    if (!string.IsNullOrEmpty(text)) return text;

                    logger.LogWarning("AI model {Model} returned an empty reply.", model);
                    return null;
                }

                var errorBody = await res.Content.ReadAsStringAsync(ct);
                var retryable = res.StatusCode == HttpStatusCode.TooManyRequests || (int)res.StatusCode >= 500;
                logger.LogWarning("AI provider returned {Status} (attempt {Attempt}/{Max}): {Body}",
                    (int)res.StatusCode, attempt, MaxAttempts, TextTools.Shorten(errorBody, 400));

                if (!retryable || attempt == MaxAttempts) return null;
                await Task.Delay(TimeSpan.FromSeconds(attempt * 2), ct);
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning("AI call failed on attempt {Attempt}/{Max}: {Reason}", attempt, MaxAttempts, e.Message);
                if (attempt == MaxAttempts) return null;
                await Task.Delay(TimeSpan.FromSeconds(attempt), ct);
            }
        }
        return null;
    }
}
