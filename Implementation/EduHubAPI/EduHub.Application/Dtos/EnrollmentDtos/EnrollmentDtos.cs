namespace EduHub.Application.Dtos.EnrollmentDtos;

/// <summary>Represents a student's enrollment in a course.</summary>
/// <param name="EnrollmentId">The enrollment identifier.</param>
/// <param name="CourseId">The course identifier.</param>
/// <param name="CourseTitle">The course title.</param>
/// <param name="ThumbnailUrl">The optional course thumbnail URL.</param>
/// <param name="InstructorName">The instructor's display name.</param>
/// <param name="ProgressPercentage">The student's course progress.</param>
/// <param name="Status">The enrollment status.</param>
/// <param name="EnrollmentDate">When the enrollment was created.</param>
public sealed record EnrollmentResponse(
    int EnrollmentId,
    int CourseId,
    string CourseTitle,
    string? ThumbnailUrl,
    string InstructorName,
    decimal ProgressPercentage,
    string Status,
    DateTime EnrollmentDate);

/// <summary>Represents a student's enrollment status for a specific course.</summary>
/// <param name="CourseId">The course identifier.</param>
/// <param name="IsEnrolled">Whether the student is enrolled.</param>
/// <param name="Status">The current enrollment status.</param>
/// <param name="ProgressPercentage">The student's course progress.</param>
public sealed record EnrollmentStatusResponse(
    int CourseId,
    bool IsEnrolled,
    string? Status,
    decimal ProgressPercentage);
