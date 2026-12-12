namespace EduHub.Application.Dtos.AnalyticsDtos;

/// <summary>
/// Per-course analytics summary for an instructor over an optional date range.
/// </summary>
/// <param name="CourseId">The course identifier.</param><param name="CourseTitle">The course title.</param><param name="TotalEnrollments">The total enrollment count.</param><param name="CompletedEnrollments">The completed enrollment count.</param><param name="CompletionRate">The completion rate.</param><param name="TotalRevenue">The total revenue.</param><param name="AverageQuizScore">The average quiz score.</param>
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
/// <param name="TotalCourses">The course count.</param><param name="TotalEnrollments">The enrollment count.</param><param name="TotalRevenue">The total revenue.</param><param name="Courses">The per-course analytics.</param>
public record InstructorAnalyticsDto(
    int TotalCourses,
    int TotalEnrollments,
    decimal TotalRevenue,
    IReadOnlyList<CourseAnalyticsDto> Courses);

/// <summary>
/// Platform-wide analytics for the admin dashboard, with a monthly revenue trend.
/// </summary>
/// <param name="TotalUsers">The total user count.</param><param name="TotalStudents">The student count.</param><param name="TotalInstructors">The instructor count.</param><param name="TotalCourses">The course count.</param><param name="TotalEnrollments">The enrollment count.</param><param name="TotalRevenue">The total revenue.</param><param name="RevenueTrend">The monthly revenue trend.</param>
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
/// <param name="Year">The calendar year.</param><param name="Month">The calendar month.</param><param name="Revenue">The revenue for the month.</param>
public record MonthlyRevenuePointDto(int Year, int Month, decimal Revenue);
