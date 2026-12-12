using EduHub.Application.Abstractions;
using EduHub.Application.Announcements;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAnnouncementService"/>.
/// </summary>
public class AnnouncementService : IAnnouncementService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notifications;

    /// <summary>Initializes the announcement service.</summary>
    /// <param name="db">The application database context.</param>
    /// <param name="notifications">The notification service.</param>
    public AnnouncementService(AppDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AnnouncementDto>> GetForCourseAsync(int courseId, CancellationToken ct = default)
    {
        return await _db.Announcements
            .Where(a => a.CourseId == courseId)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AnnouncementDto(a.Id, a.CourseId, a.Title, a.Message, a.CreatedAt))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<AnnouncementDto?> CreateAsync(int courseId, CreateAnnouncementDto dto, CancellationToken ct = default)
    {
        var courseExists = await _db.Courses.AnyAsync(c => c.Id == courseId, ct);
        if (!courseExists)
            return null;

        var announcement = new Announcement
        {
            CourseId = courseId,
            Title = dto.Title,
            Message = dto.Message,
            CreatedAt = DateTime.UtcNow
        };

        _db.Announcements.Add(announcement);
        await _db.SaveChangesAsync(ct);

        // Notify every student enrolled in this course.
        var enrolledUserIds = await _db.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToListAsync(ct);

        foreach (var userId in enrolledUserIds)
        {
            await _notifications.NotifyAsync(
                userId,
                "New announcement",
                dto.Title,
                $"/courses/{courseId}/announcements",
                ct);
        }

        return new AnnouncementDto(announcement.Id, announcement.CourseId, announcement.Title, announcement.Message, announcement.CreatedAt);
    }
}
