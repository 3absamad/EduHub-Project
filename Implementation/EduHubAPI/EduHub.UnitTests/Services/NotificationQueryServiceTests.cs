using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

public class NotificationQueryServiceTests
{
    [Fact]
    public async Task GetForUserAsync_ReturnsOnlyThatUsersNotifications()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Notifications.AddRange(
            new Notification { UserId = 1, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 2, Title = "B", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        var result = await service.GetForUserAsync(userId: 1);

        // Assert
        result.Should().ContainSingle();
        result[0].Title.Should().Be("A");
    }

    [Fact]
    public async Task MarkAsReadAsync_MarksOnlyTheSpecifiedNotificationAsRead()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        var target = new Notification { UserId = 1, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow };
        var other = new Notification { UserId = 1, Title = "B", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow };
        db.Notifications.AddRange(target, other);
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        await service.MarkAsReadAsync(target.Id, userId: 1);

        // Assert
        (await db.Notifications.FindAsync(target.Id))!.IsRead.Should().BeTrue();
        (await db.Notifications.FindAsync(other.Id))!.IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task MarkAllAsReadAsync_MarksAllOfThatUsersUnreadNotifications()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Notifications.AddRange(
            new Notification { UserId = 1, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 1, Title = "B", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 2, Title = "C", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        await service.MarkAllAsReadAsync(userId: 1);

        // Assert
        db.Notifications.Where(n => n.UserId == 1).Should().OnlyContain(n => n.IsRead);
        db.Notifications.First(n => n.UserId == 2).IsRead.Should().BeFalse();
    }
}