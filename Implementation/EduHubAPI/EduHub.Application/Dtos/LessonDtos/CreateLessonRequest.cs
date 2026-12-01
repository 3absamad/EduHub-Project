namespace EduHub.Application.Dtos.LessonDtos;

/// <summary>Request payload for creating a new lesson inside a section.</summary>
/// <param name="Title">The lesson title.</param>
/// <param name="ContentType">The content type (e.g., Video, Article, Quiz).</param>
/// <param name="DurationInMinutes">Estimated lesson duration in minutes.</param>
/// <param name="OrderIndex">Optional display order within the section. Defaults to appending at the end.</param>
/// <param name="ContentText">Optional article or text body for the lesson.</param>
/// <param name="TranscriptText">Optional transcript text used for AI summaries and search.</param>
/// <param name="IsPreview">Whether non-enrolled users can preview this lesson.</param>
public sealed record CreateLessonRequest(
    string Title,
    string ContentType,
    int DurationInMinutes,
    int? OrderIndex,
    string? ContentText,
    string? TranscriptText,
    bool IsPreview);
