using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.AnalyticsDtos;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EduHub.Domain.Enums;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAnalyticsService"/>, aggregating data directly
/// from enrollments, payments and quiz attempts.
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _db;

    /// <summary>Initializes the analytics service.</summary>
    /// <param name="db">The application database context.</param>
    public AnalyticsService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<Result<InstructorAnalyticsDto>> GetInstructorAnalyticsAsync(
        int instructorId, int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var coursesQuery = _db.Courses.AsNoTracking().Where(c => c.InstructorId == instructorId);
        if (courseId.HasValue)
            coursesQuery = coursesQuery.Where(c => c.Id == courseId.Value);

        var courseIds = await coursesQuery.Select(c => c.Id).ToListAsync(ct);
        if (courseIds.Count == 0)
            return Result<InstructorAnalyticsDto>.Fail(ErrorType.NotFound, "No courses found for this instructor.");

        var courses = new List<CourseAnalyticsDto>();
        foreach (var course in await coursesQuery.ToListAsync(ct))
        {
            var enrollmentsQuery = _db.Enrollments.AsNoTracking().Where(e => e.CourseId == course.Id);
            if (from.HasValue)
                enrollmentsQuery = enrollmentsQuery.Where(e => e.EnrollmentDate >= from.Value);
            if (to.HasValue)
                enrollmentsQuery = enrollmentsQuery.Where(e => e.EnrollmentDate <= to.Value);

            var enrollments = await enrollmentsQuery.ToListAsync(ct);
            var totalEnrollments = enrollments.Count;
            var completedEnrollments = enrollments.Count(e => e.ProgressPercentage >= 100);
            var completionRate = totalEnrollments == 0 ? 0 : (decimal)completedEnrollments / totalEnrollments * 100;

            var enrollmentIds = enrollments.Select(e => e.EnrollmentId).ToList();
            var totalRevenue = await _db.Payments.AsNoTracking()
                .Where(p => enrollmentIds.Contains(p.EnrollmentId) && p.TransactionStatus == PaymentStatus.Paid)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0;

            var studentIds = enrollments.Select(e => e.StudentId).ToList();
            var avgQuizScore = await _db.QuizAttempts.AsNoTracking()
                .Where(a => a.Quiz.Lesson.Module.CourseId == course.Id && studentIds.Contains(a.StudentId))
                .Select(a => (double?)a.Score)
                .AverageAsync(ct) ?? 0;

            courses.Add(new CourseAnalyticsDto(
                course.Id, course.Title, totalEnrollments, completedEnrollments,
                Math.Round(completionRate, 2), totalRevenue, Math.Round(avgQuizScore, 2)));
        }

        var dto = new InstructorAnalyticsDto(
            courses.Count,
            courses.Sum(c => c.TotalEnrollments),
            courses.Sum(c => c.TotalRevenue),
            courses);

        return Result<InstructorAnalyticsDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result<AdminAnalyticsDto>> GetAdminAnalyticsAsync(
        DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var totalStudents = await _db.Students.AsNoTracking().CountAsync(ct);
        var totalInstructors = await _db.Instructors.AsNoTracking().CountAsync(ct);
        var totalCourses = await _db.Courses.AsNoTracking().CountAsync(ct);

        var enrollmentsQuery = _db.Enrollments.AsNoTracking().AsQueryable();
        if (from.HasValue)
            enrollmentsQuery = enrollmentsQuery.Where(e => e.EnrollmentDate >= from.Value);
        if (to.HasValue)
            enrollmentsQuery = enrollmentsQuery.Where(e => e.EnrollmentDate <= to.Value);

        var totalEnrollments = await enrollmentsQuery.CountAsync(ct);

        var paymentsQuery = _db.Payments.AsNoTracking().Where(p => p.TransactionStatus == PaymentStatus.Paid);
        if (from.HasValue)
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate >= from.Value);
        if (to.HasValue)
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate <= to.Value);

        var totalRevenue = await paymentsQuery.SumAsync(p => (decimal?)p.Amount, ct) ?? 0;

        // Loaded into memory before grouping so this also works against the in-memory
        // provider used by unit tests, not just SQL Server.
        var paidPayments = await paymentsQuery.ToListAsync(ct);

        var trend = paidPayments
            .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
            .Select(g => new MonthlyRevenuePointDto(g.Key.Year, g.Key.Month, g.Sum(p => p.Amount)))
            .OrderBy(p => p.Year).ThenBy(p => p.Month)
            .ToList();

        var dto = new AdminAnalyticsDto(
            totalStudents + totalInstructors, totalStudents, totalInstructors,
            totalCourses, totalEnrollments, totalRevenue, trend);

        return Result<AdminAnalyticsDto>.Success(dto);
    }
}
