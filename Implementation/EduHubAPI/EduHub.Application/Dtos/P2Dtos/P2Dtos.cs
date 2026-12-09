namespace EduHub.Application.Dtos.P2Dtos;

/// <summary>
/// Contains the rating and comment submitted by a student.
/// </summary>
public sealed record ReviewRequest(int RatingValue, string Comment);
/// <summary>
/// Represents a saved course review and its author.
/// </summary>
public sealed record ReviewResponse(int ReviewId, int CourseId, int StudentId, string StudentName, int RatingValue, string Comment, DateTime ReviewDate);
/// <summary>
/// Contains the paged reviews and aggregate course rating information.
/// </summary>
public sealed record ReviewSummaryResponse(double AverageRating, int ReviewCount, IReadOnlyDictionary<int,int> RatingDistribution, IReadOnlyList<ReviewResponse> Reviews, int Page, int PageSize, int TotalCount);
/// <summary>
/// Contains the title and message for a course announcement.
/// </summary>
public sealed record AnnouncementRequest(string Title, string Message);
/// <summary>
/// Represents a published course announcement.
/// </summary>
public sealed record AnnouncementResponse(int Id, int CourseId, string Title, string Message, DateTime CreatedAt);
/// <summary>
/// Represents the editable profile information for the current user.
/// </summary>
public sealed record ProfileResponse(int UserId, string Email, string FirstName, string LastName, string? Bio, string? ProfilePictureUrl, string? EducationLevel, string? Qualifications);
/// <summary>
/// Contains profile fields that the current user can update.
/// </summary>
public sealed record UpdateProfileRequest(string FirstName, string LastName, string? Bio, string? ProfilePictureUrl, string? EducationLevel, string? Qualifications);
/// <summary>
/// Contains the current password and the requested replacement password.
/// </summary>
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
/// <summary>
/// Describes a video file successfully stored for a lesson.
/// </summary>
public sealed record VideoResponse(int LessonId, string FileName, string ContentType, long SizeBytes);
/// <summary>
/// Contains a temporary video playback URL and its expiration time.
/// </summary>
public sealed record VideoStreamResponse(int LessonId, string Url, DateTime ExpiresAtUtc);
/// <summary>
/// Contains course and learner performance metrics for an instructor.
/// </summary>
public sealed record InstructorAnalyticsResponse(int CourseCount, int PublishedCourseCount, int TotalEnrollments, double AverageRating, int ReviewCount, decimal CompletionRate);
/// <summary>
/// Contains platform-wide user, course, enrolment, and rating metrics.
/// </summary>
public sealed record AdminAnalyticsResponse(int UserCount, int StudentCount, int InstructorCount, int CourseCount, int PublishedCourseCount, int EnrollmentCount, int ReviewCount, double AverageRating);
