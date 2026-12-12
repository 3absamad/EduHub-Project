namespace EduHub.Domain.Enums;

/// <summary>
/// this enum represents the different statuses a course can have within the EduHub platform.
/// </summary>
public enum CourseStatus
{
    /// <summary>Course is being authored by the instructor and is not visible in the catalog.</summary>
    Draft,
    /// <summary>Course has been submitted and is awaiting administrator approval.</summary>
    PendingApproval,
    /// <summary>Course is approved and publicly visible for enrollment.</summary>
    Published,
    /// <summary>Course submission was rejected by an administrator.</summary>
    Rejected
}