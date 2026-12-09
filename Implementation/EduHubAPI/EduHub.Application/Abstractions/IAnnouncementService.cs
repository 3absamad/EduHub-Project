using EduHub.Application.Announcements;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Creates and reads course announcements, and notifies enrolled students
/// when a new announcement is published.
/// </summary>
public interface IAnnouncementService
{
    /// <summary>
    /// Gets the announcements published for a course.
    /// </summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>The announcements associated with the course.</returns>
    Task<IReadOnlyList<AnnouncementDto>> GetForCourseAsync(int courseId, CancellationToken ct = default);

    /// <summary>
    /// Creates a new announcement for the course and notifies every enrolled student.
    /// </summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="dto">The announcement data.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>The created announcement, or null if the course does not exist.</returns>
    Task<AnnouncementDto?> CreateAsync(int courseId, CreateAnnouncementDto dto, CancellationToken ct = default);
}
