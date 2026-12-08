namespace EduHub.Application.Dtos.AnalyticsDtos;

/// <summary>
/// Per-course analytics summary for an instructor over an optional date range.
/// </summary>
public record CourseAnalyticsDto(
    int CourseId,
    string CourseTitle,
    int TotalEnrollments,
    int CompletedEnrollments,
    decimal CompletionRate,
    decimal TotalRevenue,
    double AverageQuizScore);

/// <summary>
/// Aggregated analytics for an instructor across all of their courses.
/// </summary>
public record InstructorAnalyticsDto(
    int TotalCourses,
    int TotalEnrollments,
    decimal TotalRevenue,
    IReadOnlyList<CourseAnalyticsDto> Courses);

/// <summary>
/// Platform-wide analytics for the admin dashboard, with a monthly revenue trend.
/// </summary>
public record AdminAnalyticsDto(
    int TotalUsers,
    int TotalStudents,
    int TotalInstructors,
    int TotalCourses,
    int TotalEnrollments,
    decimal TotalRevenue,
    IReadOnlyList<MonthlyRevenuePointDto> RevenueTrend);

/// <summary>
/// One point in a monthly revenue trend series.
/// </summary>
public record MonthlyRevenuePointDto(int Year, int Month, decimal Revenue);