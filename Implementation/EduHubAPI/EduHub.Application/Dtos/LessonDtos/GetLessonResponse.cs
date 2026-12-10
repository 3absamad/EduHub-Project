namespace EduHub.Application.Dtos.LessonDtos;

/// <summary>Response representation of a lesson (omits private video blob storage names).</summary>
/// <param name="Id">The lesson identifier.</param>
/// <param name="ModuleId">The parent section (module) identifier.</param>
/// <param name="Title">The lesson title.</param>
/// <param name="ContentType">The lesson content type.</param>
/// <param name="DurationInMinutes">Estimated duration in minutes.</param>
/// <param name="OrderIndex">The display order within the section.</param>
/// <param name="IsPreview">Whether the lesson is available as a free preview.</param>
/// <param name="HasVideo">Indicates whether a video has been uploaded for this lesson.</param>
/// <param name="ContentText">Optional article or text content.</param>
/// <param name="TranscriptText">Optional transcript text.</param>
/// <param name="QuizId">Optional quiz identifier associated with this lesson.</param>
public sealed record GetLessonResponse(
    int Id,
    int ModuleId,
    string Title,
    string ContentType,
    int DurationInMinutes,
    int OrderIndex,
    bool IsPreview,
    bool HasVideo,
    string? ContentText,
    string? TranscriptText,
    int? QuizId = null);
