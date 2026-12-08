using EduHub.Application.Announcements;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Creates and reads course announcements, and notifies enrolled students
/// when a new announcement is published.
/// </summary>
public interface IAnnouncementService
{
    Task<IReadOnlyList<AnnouncementDto>> GetForCourseAsync(int courseId, CancellationToken ct = default);

    /// <summary>
    /// Creates a new announcement for the course and notifies every enrolled student.
    /// </summary>
    /// <returns>The created announcement, or null if the course does not exist.</returns>
    Task<AnnouncementDto?> CreateAsync(int courseId, CreateAnnouncementDto dto, CancellationToken ct = default);
}