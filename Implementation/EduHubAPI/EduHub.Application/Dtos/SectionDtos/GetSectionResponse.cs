using EduHub.Application.Dtos.LessonDtos;

namespace EduHub.Application.Dtos.SectionDtos;

/// <summary>Response representation of a course section (module) and its ordered lessons.</summary>
/// <param name="Id">The section identifier.</param>
/// <param name="CourseId">The parent course identifier.</param>
/// <param name="Title">The section title.</param>
/// <param name="OrderIndex">The display order within the course.</param>
/// <param name="Lessons">Ordered lessons inside this section.</param>
public sealed record GetSectionResponse(
    int Id,
    int CourseId,
    string Title,
    int OrderIndex,
    IReadOnlyList<GetLessonResponse> Lessons);
