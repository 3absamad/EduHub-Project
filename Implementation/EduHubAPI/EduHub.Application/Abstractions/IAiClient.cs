namespace EduHub.Application.Abstractions;

/// <summary>
/// Low-level client for calling an AI text-completion provider.
/// Implementations may call OpenAI, Azure OpenAI, or any other provider.
/// </summary>
public interface IAiClient
{
    /// <summary>
    /// Sends a system instruction and a user prompt to the AI provider and returns the completion text.
    /// </summary>
    Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);
}