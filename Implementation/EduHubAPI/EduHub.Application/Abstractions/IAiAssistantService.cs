using EduHub.Application.Ai;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Answers a student's question using only the enrolled course's own materials (grounded answers).
/// </summary>
public interface IAiAssistantService
{
    /// <summary>
    /// Answers the question using the course's lesson transcripts/content only.
    /// Returns null if the course does not exist.
    /// </summary>
    Task<EduHub.Application.Common.Result<AiAnswerDto>> AskAsync(int courseId, int? userId, string question, CancellationToken ct = default);
}