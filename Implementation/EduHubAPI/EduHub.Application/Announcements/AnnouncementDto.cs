namespace EduHub.Application.Announcements;

/// <summary>
/// Represents an announcement returned to the client.
/// </summary>
public record AnnouncementDto(
    int Id,
    int CourseId,
    string Title,
    string Message,
    DateTime CreatedAt
);

/// <summary>
/// Data required to create a new announcement for a course.
/// </summary>
public record CreateAnnouncementDto(
    string Title,
    string Message
);