using System.Net.Http.Json;
using EduHub.Application.Notifications;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using EduHub.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.IntegrationTests.Notifications;

public class NotificationsEndpointTests : IClassFixture<CustomWebAppFactory>
{
    private readonly CustomWebAppFactory _factory;

    public NotificationsEndpointTests(CustomWebAppFactory factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Creates a brand-new user with a unique id/email and returns its id, avoiding
    /// collisions with any users the app's startup seeders may have already inserted.
    /// </summary>
    private static async Task<int> CreateUserAsync(AppDbContext db)
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var user = new User { UserName = $"user_{unique}", Email = $"{unique}@test.com", FirstName = "User", LastName = unique };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    [Fact]
    public async Task GetMine_ReturnsOnlyTheRequestedUsersNotifications()
    {
        // Arrange: create two fresh users (ids assigned by the database) and their notifications.
        int userAId, userBId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            userAId = await CreateUserAsync(db);
            userBId = await CreateUserAsync(db);

            db.Notifications.AddRange(
                new Notification { UserId = userAId, Title = "Mine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
                new Notification { UserId = userBId, Title = "NotMine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }

        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync($"/api/notifications?userId={userAId}");
        var notifications = await response.Content.ReadFromJsonAsync<List<NotificationDto>>();

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        notifications.Should().ContainSingle();
        notifications![0].Title.Should().Be("Mine");
    }

    [Fact]
    public async Task MarkAsRead_ThenGetMine_ReflectsAsRead()
    {
        int userId;
        int notificationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            userId = await CreateUserAsync(db);

            var notification = new Notification { UserId = userId, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow };
            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
            notificationId = notification.Id;
        }

        var client = _factory.CreateClient();

        // Act
        var markResponse = await client.PostAsync($"/api/notifications/{notificationId}/read?userId={userId}", content: null);
        var getResponse = await client.GetAsync($"/api/notifications?userId={userId}");
        var notifications = await getResponse.Content.ReadFromJsonAsync<List<NotificationDto>>();

        // Assert
        markResponse.IsSuccessStatusCode.Should().BeTrue();
        notifications!.Single(n => n.Id == notificationId).IsRead.Should().BeTrue();
    }
}