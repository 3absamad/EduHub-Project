namespace EduHub.Application.Abstractions;

/// <summary>
/// Answers general platform support questions, grounded only in the admin-approved
/// support documents (FAQ-style knowledge base) — not tied to any specific course.
/// </summary>
public interface ISupportChatService
{
    /// <summary>
    /// Answers a general support question about the platform using only approved
    /// support documents as context.
    /// </summary>
    Task<EduHub.Application.Common.Result<string>> AskAsync(int? userId, string question, CancellationToken ct = default);
}