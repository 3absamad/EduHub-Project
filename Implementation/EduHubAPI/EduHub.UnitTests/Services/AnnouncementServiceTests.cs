using EduHub.Application.Abstractions;
using EduHub.Application.Announcements;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;
using Moq;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests for <see cref="EduHub.Infrastructure.Services.AnnouncementService"/> creation and notification dispatch.
/// </summary>
public class AnnouncementServiceTests
{
    /// <summary>
    /// Verifies that creating an announcement sends notifications only to students enrolled in that course.
    /// </summary>
    [Fact]
    public async Task CreateAsync_NotifiesOnlyStudentsEnrolledInThatCourse_NotEveryone()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();

        var course = new Course { Id = 10, Title = "Course A", Description = "desc", InstructorId = 1, SubCategoryId = 1 };
        var otherCourse = new Course { Id = 20, Title = "Course B", Description = "desc", InstructorId = 1, SubCategoryId = 1 };
        db.Courses.AddRange(course, otherCourse);

        // Student 100 is enrolled in the target course; student 200 is enrolled in a different course only.
        db.Enrollments.AddRange(
            new Enrollment { StudentId = 100, CourseId = 10, EnrollmentDate = DateTime.UtcNow },
            new Enrollment { StudentId = 200, CourseId = 20, EnrollmentDate = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var notificationsMock = new Mock<INotificationService>();
        var service = new EduHub.Infrastructure.Services.AnnouncementService(db, notificationsMock.Object);

        // Act
        var result = await service.CreateAsync(10, new CreateAnnouncementDto("Heads up", "New lesson added"));

        // Assert
        result.Should().NotBeNull();
        notificationsMock.Verify(n => n.NotifyAsync(100, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
        notificationsMock.Verify(n => n.NotifyAsync(200, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Verifies that creating an announcement for a missing course returns <see langword="null"/>.
    /// </summary>
    [Fact]
    public async Task CreateAsync_CourseDoesNotExist_ReturnsNull()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var notificationsMock = new Mock<INotificationService>();
        var service = new EduHub.Infrastructure.Services.AnnouncementService(db, notificationsMock.Object);

        // Act
        var result = await service.CreateAsync(999, new CreateAnnouncementDto("Title", "Message"));

        // Assert
        result.Should().BeNull();
    }
}