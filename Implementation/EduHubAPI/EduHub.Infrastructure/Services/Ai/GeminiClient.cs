using System.Net;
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
    private const int MaxAttempts = 3;

    /// <inheritdoc />
    public async Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct)
    {
        var key = config["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
        {
            // Error (not warning): this is the #1 reason the assistant "does not answer".
            logger.LogError("Ai:ApiKey is empty, so Gemini is NOT being called and the built-in fallback is used. " +
                            "Set it with user-secrets or the Ai__ApiKey environment variable.");
            return null;
        }

        var model = config["Ai:Model"] ?? "gemini-3.5-flash-lite";

        // Thinking tokens count against maxOutputTokens, so a small limit can leave an EMPTY answer.
        var maxTokens = int.TryParse(config["Ai:MaxOutputTokens"], out var m) && m > 0 ? m : 2048;
        var thinkingLevel = config["Ai:ThinkingLevel"];   // optional: "minimal" | "low" | "medium" | "high"

        var generationConfig = new Dictionary<string, object>
        {
            ["temperature"] = 0.2,
            ["maxOutputTokens"] = maxTokens
        };
        if (!string.IsNullOrWhiteSpace(thinkingLevel))
            generationConfig["thinkingConfig"] = new Dictionary<string, object> { ["thinkingLevel"] = thinkingLevel };

        var body = new
        {
            systemInstruction = new { parts = new[] { new { text = system } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = prompt } } } },
            generationConfig
        };

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{model}:generateContent")
                {
                    Content = JsonContent.Create(body)
                };
                req.Headers.Add("x-goog-api-key", key);

                using var res = await http.SendAsync(req, ct);
                if (!res.IsSuccessStatusCode)
                {
                    var errorBody = await res.Content.ReadAsStringAsync(ct);
                    var retryable = res.StatusCode == HttpStatusCode.TooManyRequests || (int)res.StatusCode >= 500;
                    logger.LogWarning("Gemini returned {Status} for model {Model} (attempt {Attempt}/{Max}): {Body}",
                        (int)res.StatusCode, model, attempt, MaxAttempts, TextTools.Shorten(errorBody, 400));

                    if (!retryable || attempt == MaxAttempts) return null;
                    await Task.Delay(TimeSpan.FromSeconds(attempt * 2), ct);
                    continue;
                }

                var json = await res.Content.ReadFromJsonAsync<JsonElement>(ct);
                return ReadText(json, model);
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning("Gemini call failed on attempt {Attempt}/{Max}: {Reason}", attempt, MaxAttempts, e.Message);
                if (attempt == MaxAttempts) return null;
                await Task.Delay(TimeSpan.FromSeconds(attempt), ct);
            }
        }
        return null;
    }

    private string? ReadText(JsonElement json, string model)
    {
        if (!json.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            // Usually a blocked prompt: promptFeedback.blockReason tells why.
            var reason = json.TryGetProperty("promptFeedback", out var fb) &&
                         fb.TryGetProperty("blockReason", out var br) ? br.GetString() : "no candidates";
            logger.LogWarning("Gemini model {Model} returned no answer ({Reason}).", model, reason);
            return null;
        }

        var candidate = candidates[0];
        var finish = candidate.TryGetProperty("finishReason", out var fr) ? fr.GetString() : null;

        if (!candidate.TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts))
        {
            logger.LogWarning("Gemini model {Model} returned an empty candidate (finishReason={Finish}).", model, finish);
            return null;
        }

        var sb = new StringBuilder();
        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True) continue;
            if (part.TryGetProperty("text", out var text)) sb.Append(text.GetString());
        }

        var reply = sb.ToString().Trim();
        if (reply.Length == 0)
        {
            logger.LogWarning("Gemini model {Model} returned an empty reply (finishReason={Finish}). " +
                              "Raise Ai:MaxOutputTokens or lower Ai:ThinkingLevel.", model, finish);
            return null;
        }

        if (finish == "MAX_TOKENS")
            logger.LogWarning("Gemini reply was cut off (MAX_TOKENS). Raise Ai:MaxOutputTokens.");

        return reply;
    }
}
