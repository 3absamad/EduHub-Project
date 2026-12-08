namespace EduHub.Application.Dtos.LessonDtos;

/// <summary>Request payload for updating an existing lesson.</summary>
/// <param name="Title">The updated lesson title.</param>
/// <param name="ContentType">The updated content type (e.g., Video, Article, Quiz).</param>
/// <param name="DurationInMinutes">Updated estimated lesson duration in minutes.</param>
/// <param name="OrderIndex">The updated display order within the section.</param>
/// <param name="ContentText">Optional updated article or text body.</param>
/// <param name="TranscriptText">Optional updated transcript text.</param>
/// <param name="IsPreview">Whether non-enrolled users can preview this lesson.</param>
public sealed record UpdateLessonRequest(
    string Title,
    string ContentType,
    int DurationInMinutes,
    int OrderIndex,
    string? ContentText,
    string? TranscriptText,
    bool IsPreview);
