namespace EduHub.Application.Ai;

/// <summary>
/// AI-generated summary of a lesson's transcript.
/// </summary>
public record AiSummaryDto(int LessonId, string Summary, bool IsAiGenerated);