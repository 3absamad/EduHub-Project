
using EduHub.Application.Abstractions;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Persistence.Repositories;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Moq;
using UnitOfWork = EduHub.Infrastructure.Persistence.Repositories.UnitOfWork;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests verifying progress milestone notification behavior in <see cref="LearningService"/>.
/// </summary>
public class MilestoneTests
{
    private static (LearningService Sut, Mock<INotificationService> Notifications, AppDbContext Db) Build(int studentId)
    {
        var db = TestDbContextFactory.Create();

        db.Courses.Add(new Course { Id = 1, Title = "Course A", Description = "desc", InstructorId = 1, SubCategoryId = 1 });
        db.Modules.Add(new Module { Id = 1, CourseId = 1, Title = "Module 1", OrderIndex = 1 });
        db.Lessons.AddRange(
            new Lesson { Id = 1, ModuleId = 1, Title = "Lesson 1", ContentType = "video", OrderIndex = 1 },
            new Lesson { Id = 2, ModuleId = 1, Title = "Lesson 2", ContentType = "video", OrderIndex = 2 });
        db.Enrollments.Add(new Enrollment { StudentId = studentId, CourseId = 1, EnrollmentDate = DateTime.UtcNow, ProgressPercentage = 0 });
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var unitOfWork = new UnitOfWork(db);
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(studentId);

        var enrollmentAccess = new Mock<IEnrollmentAccess>();
        enrollmentAccess.Setup(e => e.IsEnrolledStudentAsync(studentId, 1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var notifications = new Mock<INotificationService>();

        var sut = new LearningService(unitOfWork, currentUser.Object, enrollmentAccess.Object, notifications.Object);
        return (sut, notifications, db);
    }

    /// <summary>
    /// Verifies that reaching 50% course completion triggers a single halfway milestone notification.
    /// </summary>
    [Fact]
    public async Task MarkCompleteAsync_ReachingHalfway_SendsOneHalfwayNotification()
    {
        var (sut, notifications, _) = Build(studentId: 100);

        var result = await sut.MarkCompleteAsync(lessonId: 1);

        result.IsSuccess.Should().BeTrue();
        notifications.Verify(n => n.NotifyAsync(100, "Halfway there!", It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
        notifications.Verify(n => n.NotifyAsync(100, "Course completed!", It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Verifies that reaching 100% course completion triggers only the course completed notification.
    /// </summary>
    [Fact]
    public async Task MarkCompleteAsync_ReachingFullCompletion_SendsOnlyCompletedNotification()
    {
        var (sut, notifications, db) = Build(studentId: 100);

        await sut.MarkCompleteAsync(lessonId: 1); // reaches 50%
        notifications.Invocations.Clear();
        db.ChangeTracker.Clear();

        var result = await sut.MarkCompleteAsync(lessonId: 2); // reaches 100%

        result.IsSuccess.Should().BeTrue();
        notifications.Verify(n => n.NotifyAsync(100, "Course completed!", It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
        notifications.Verify(n => n.NotifyAsync(100, "Halfway there!", It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Verifies that marking an already completed lesson complete again does not send duplicate notifications.
    /// </summary>
    [Fact]
    public async Task MarkCompleteAsync_CalledTwiceForSameLesson_DoesNotSendDuplicateNotification()
    {
        var (sut, notifications, _) = Build(studentId: 100);

        await sut.MarkCompleteAsync(lessonId: 1);
        notifications.Invocations.Clear();

        var result = await sut.MarkCompleteAsync(lessonId: 1); // already completed before

        result.IsSuccess.Should().BeTrue();
        notifications.Verify(n => n.NotifyAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
