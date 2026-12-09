namespace EduHub.Application.Announcements;

/// <summary>
/// Represents an announcement returned to the client.
/// </summary>
/// <param name="Id">The announcement identifier.</param>
/// <param name="CourseId">The course identifier.</param>
/// <param name="Title">The announcement title.</param>
/// <param name="Message">The announcement message.</param>
/// <param name="CreatedAt">The announcement creation time.</param>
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
/// <param name="Title">The announcement title.</param>
/// <param name="Message">The announcement message.</param>
public record CreateAnnouncementDto(
    string Title,
    string Message
);
