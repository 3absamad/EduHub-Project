namespace EduHub.Application.Dtos.LessonDtos;

/// <summary>Request payload for reordering all lessons within a section.</summary>
/// <param name="LessonIds">Ordered list of all lesson IDs belonging to the section.</param>
public sealed record ReorderLessonsRequest(IReadOnlyList<int> LessonIds);
