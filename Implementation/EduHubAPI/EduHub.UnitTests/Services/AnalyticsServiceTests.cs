using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests for <see cref="AnalyticsService"/> instructor and platform-wide analytics queries.
/// </summary>
public class AnalyticsServiceTests
{
    /// <summary>
    /// Verifies that instructor analytics accurately aggregates courses, enrollments, completion rate, and revenue.
    /// </summary>
    [Fact]
    public async Task GetInstructorAnalyticsAsync_KnownData_ReturnsCorrectNumbers()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();

        var course = new Course { Id = 1, Title = "Course A", Description = "desc", InstructorId = 7, SubCategoryId = 1 };
        db.Courses.Add(course);

        // 2 enrollments: one fully completed (100%), one not (50%).
        var e1 = new Enrollment { EnrollmentId = 1, StudentId = 100, CourseId = 1, EnrollmentDate = DateTime.UtcNow, ProgressPercentage = 100 };
        var e2 = new Enrollment { EnrollmentId = 2, StudentId = 200, CourseId = 1, EnrollmentDate = DateTime.UtcNow, ProgressPercentage = 50 };
        db.Enrollments.AddRange(e1, e2);

        // Known revenue: 100 + 150 = 250.
        db.Payments.AddRange(
            new Payment { EnrollmentId = 1, Amount = 100, Currency = "USD", PaymentDate = DateTime.UtcNow, PaymentMethod = "card", TransactionStatus = PaymentStatus.Paid },
            new Payment { EnrollmentId = 2, Amount = 150, Currency = "USD", PaymentDate = DateTime.UtcNow, PaymentMethod = "card", TransactionStatus = PaymentStatus.Paid });

        await db.SaveChangesAsync();

        var service = new AnalyticsService(db);

        // Act
        var result = await service.GetInstructorAnalyticsAsync(instructorId: 7, courseId: null, from: null, to: null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCourses.Should().Be(1);
        result.Value.TotalEnrollments.Should().Be(2);
        result.Value.TotalRevenue.Should().Be(250);
        result.Value.Courses[0].CompletedEnrollments.Should().Be(1);
        result.Value.Courses[0].CompletionRate.Should().Be(50); // 1 of 2 completed = 50%.
    }

    /// <summary>
    /// Verifies that requesting analytics for an instructor with no courses returns not found.
    /// </summary>
    [Fact]
    public async Task GetInstructorAnalyticsAsync_InstructorHasNoCourses_ReturnsNotFound()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new AnalyticsService(db);

        // Act
        var result = await service.GetInstructorAnalyticsAsync(instructorId: 999, courseId: null, from: null, to: null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ErrorType.NotFound);
    }

    /// <summary>
    /// Verifies that platform analytics returns zeroed metrics when no data exists.
    /// </summary>
    [Fact]
    public async Task GetAdminAnalyticsAsync_EmptyPlatform_ReturnsZeroedOutDto()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var service = new AnalyticsService(db);

        // Act
        var result = await service.GetAdminAnalyticsAsync(from: null, to: null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalUsers.Should().Be(0);
        result.Value.TotalCourses.Should().Be(0);
        result.Value.TotalEnrollments.Should().Be(0);
        result.Value.TotalRevenue.Should().Be(0);
        result.Value.RevenueTrend.Should().BeEmpty();
    }
}