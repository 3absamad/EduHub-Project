using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Services;
using EduHub.UnitTests.TestHelpers;
using FluentAssertions;

namespace EduHub.UnitTests.Services;

/// <summary>
/// Unit tests for <see cref="NotificationQueryService"/> filtering, pagination, and read-state updates.
/// </summary>
public class NotificationQueryServiceTests
{
    /// <summary>
    /// Verifies that querying notifications returns only records belonging to the specified user.
    /// </summary>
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
        result.Items.Should().ContainSingle();
        result.Items[0].Title.Should().Be("A");
        result.TotalCount.Should().Be(1);
    }

    /// <summary>
    /// Verifies that setting <c>unreadOnly</c> excludes notifications already marked as read.
    /// </summary>
    [Fact]
    public async Task GetForUserAsync_UnreadOnly_ExcludesReadNotifications()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Notifications.AddRange(
            new Notification { UserId = 1, Title = "Unread", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 1, Title = "Read", Message = "msg", Type = "General", IsRead = true, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        var result = await service.GetForUserAsync(userId: 1, unreadOnly: true);

        // Assert
        result.Items.Should().ContainSingle();
        result.Items[0].Title.Should().Be("Unread");
    }

    /// <summary>
    /// Verifies that notification pagination returns the requested slice and total record count.
    /// </summary>
    [Fact]
    public async Task GetForUserAsync_Pagination_ReturnsCorrectPage()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        for (var i = 0; i < 5; i++)
        {
            db.Notifications.Add(new Notification
            {
                UserId = 1,
                Title = $"N{i}",
                Message = "msg",
                Type = "General",
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        }
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        var result = await service.GetForUserAsync(userId: 1, page: 2, pageSize: 2);

        // Assert
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(5);
        result.Page.Should().Be(2);
    }

    /// <summary>
    /// Verifies that unread count reflects only unread notifications for the target user.
    /// </summary>
    [Fact]
    public async Task GetUnreadCountAsync_ReturnsOnlyUnreadCountForThatUser()
    {
        // Arrange
        using var db = TestDbContextFactory.Create();
        db.Notifications.AddRange(
            new Notification { UserId = 1, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 1, Title = "B", Message = "msg", Type = "General", IsRead = true, CreatedAt = DateTime.UtcNow },
            new Notification { UserId = 2, Title = "C", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new NotificationQueryService(db);

        // Act
        var count = await service.GetUnreadCountAsync(userId: 1);

        // Assert
        count.Should().Be(1);
    }

    /// <summary>
    /// Verifies that marking a single notification as read leaves other notifications unread.
    /// </summary>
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

    /// <summary>
    /// Verifies that marking all notifications as read affects only the specified user's notifications.
    /// </summary>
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