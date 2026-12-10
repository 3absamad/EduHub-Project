namespace EduHub.Web.Models;

/// <summary>View model for the AI study helper partial view.</summary>
/// <param name="CourseId">The course identifier.</param>
/// <param name="LessonId">Optional current lesson identifier.</param>
public sealed record AiPanelModel(int CourseId, int? LessonId = null);