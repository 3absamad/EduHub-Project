namespace EduHub.Application.Dtos.EnrollmentDtos;

/// <summary>Represents a student's enrollment in a course.</summary>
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
public sealed record EnrollmentStatusResponse(
    int CourseId,
    bool IsEnrolled,
    string? Status,
    decimal ProgressPercentage);
