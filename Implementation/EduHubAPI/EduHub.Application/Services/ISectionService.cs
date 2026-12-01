using EduHub.Application.Common.Result;
using EduHub.Application.Dtos.SectionDtos;

namespace EduHub.Application.Services;

/// <summary>Manages sections (modules) within courses.</summary>
public interface ISectionService
{
    /// <summary>Retrieves all ordered sections (and their lessons) for a course.</summary>
    Task<Result<IReadOnlyList<GetSectionResponse>>> GetAllByCourseAsync(int courseId, CancellationToken ct = default);

    /// <summary>Retrieves a single section (and its lessons) by identifier.</summary>
    Task<Result<GetSectionResponse>> GetByIdAsync(int sectionId, CancellationToken ct = default);

    /// <summary>Adds a new section to a course owned by the current instructor.</summary>
    Task<Result<GetSectionResponse>> CreateAsync(int courseId, CreateSectionRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing section after verifying course ownership.</summary>
    Task<Result<GetSectionResponse>> UpdateAsync(int sectionId, UpdateSectionRequest request, CancellationToken ct = default);

    /// <summary>Reorders all sections inside a course after verifying course ownership.</summary>
    Task<Result> ReorderAsync(int courseId, ReorderSectionsRequest request, CancellationToken ct = default);

    /// <summary>Deletes a section and its lessons after verifying course ownership.</summary>
    Task<Result> DeleteAsync(int sectionId, CancellationToken ct = default);
}
