namespace EduHub.Application.Dtos.SectionDtos;

/// <summary>Request payload for creating a new section (module) inside a course.</summary>
/// <param name="Title">The section title.</param>
/// <param name="OrderIndex">Optional display order. Defaults to appending after existing sections.</param>
public sealed record CreateSectionRequest(string Title, int? OrderIndex);
