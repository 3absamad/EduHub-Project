using EduHub.Application.Ai;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Generates an AI summary of a lesson's video transcript.
/// </summary>
public interface IAiSummaryService
{
    /// <summary>
    /// Summarizes the lesson's transcript. Returns null if the lesson does not exist,
    /// and fails with <c>Unprocessable</c> if the lesson has no transcript text yet.
    /// </summary>
    Task<EduHub.Application.Common.Result<AiSummaryDto>> SummarizeAsync(int lessonId, int? userId, CancellationToken ct = default);
}