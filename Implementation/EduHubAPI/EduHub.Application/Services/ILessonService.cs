using EduHub.Application.Common.Result;
using EduHub.Application.Dtos.LessonDtos;

namespace EduHub.Application.Services;

/// <summary>Manages lessons within course sections (modules).</summary>
public interface ILessonService
{
    /// <summary>Retrieves all ordered lessons inside a section.</summary>
    Task<Result<IReadOnlyList<GetLessonResponse>>> GetAllBySectionAsync(int sectionId, CancellationToken ct = default);

    /// <summary>Retrieves a single lesson by identifier.</summary>
    Task<Result<GetLessonResponse>> GetByIdAsync(int lessonId, CancellationToken ct = default);

    /// <summary>Adds a new lesson to a section after verifying parent course ownership.</summary>
    Task<Result<GetLessonResponse>> CreateAsync(int sectionId, CreateLessonRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing lesson after verifying parent course ownership.</summary>
    Task<Result<GetLessonResponse>> UpdateAsync(int lessonId, UpdateLessonRequest request, CancellationToken ct = default);

    /// <summary>Reorders all lessons inside a section after verifying parent course ownership.</summary>
    Task<Result> ReorderAsync(int sectionId, ReorderLessonsRequest request, CancellationToken ct = default);

    /// <summary>Deletes a lesson after verifying parent course ownership.</summary>
    Task<Result> DeleteAsync(int lessonId, CancellationToken ct = default);
}
