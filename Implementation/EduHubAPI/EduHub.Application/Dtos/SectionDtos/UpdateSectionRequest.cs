namespace EduHub.Application.Dtos.SectionDtos;

/// <summary>Request payload for updating an existing section (module).</summary>
/// <param name="Title">The updated section title.</param>
/// <param name="OrderIndex">The updated display order.</param>
public sealed record UpdateSectionRequest(string Title, int OrderIndex);
