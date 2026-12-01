namespace EduHub.Application.Dtos.SectionDtos;

/// <summary>Request payload for reordering all sections within a course.</summary>
/// <param name="SectionIds">Ordered list of all section IDs belonging to the course.</param>
public sealed record ReorderSectionsRequest(IReadOnlyList<int> SectionIds);
