using EduHub.Application.Abstractions;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Temporary fake implementation of <see cref="IAiClient"/> used until a real
/// AI provider (OpenAI/Azure OpenAI) key is available. Returns a deterministic
/// placeholder response so the rest of the AI features can be built and tested now.
/// </summary>
public class FakeAiClient : IAiClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        var response = $"[Fake AI response] Based on the provided content, here is a placeholder answer for: \"{Truncate(userPrompt, 80)}\"";
        return Task.FromResult(response);
    }

    private static string Truncate(string text, int maxLength) =>
        text.Length <= maxLength ? text : text[..maxLength] + "...";
}