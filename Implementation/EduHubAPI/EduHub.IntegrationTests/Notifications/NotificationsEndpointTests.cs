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

    [Fact]
    public async Task GetMine_ReturnsOnlyTheRequestedUsersNotifications()
    {
        // Arrange: seed the two users and their notifications (Notification.UserId has a
        // foreign key to AspNetUsers, so the users must exist first).
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Users.AddRange(
                new User { Id = 1, UserName = "user1", Email = "user1@test.com", FirstName = "User", LastName = "One" },
                new User { Id = 2, UserName = "user2", Email = "user2@test.com", FirstName = "User", LastName = "Two" });
            db.Notifications.AddRange(
                new Notification { UserId = 1, Title = "Mine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
                new Notification { UserId = 2, Title = "NotMine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }

        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/notifications?userId=1");
        var notifications = await response.Content.ReadFromJsonAsync<List<NotificationDto>>();

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        notifications.Should().ContainSingle();
        notifications![0].Title.Should().Be("Mine");
    }

    [Fact]
    public async Task MarkAsRead_ThenGetMine_ReflectsAsRead()
    {
        int notificationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Users.Add(new User { Id = 5, UserName = "user5", Email = "user5@test.com", FirstName = "User", LastName = "Five" });
            var notification = new Notification { UserId = 5, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow };
            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
            notificationId = notification.Id;
        }

        var client = _factory.CreateClient();

        // Act
        var markResponse = await client.PostAsync($"/api/notifications/{notificationId}/read?userId=5", content: null);
        var getResponse = await client.GetAsync("/api/notifications?userId=5");
        var notifications = await getResponse.Content.ReadFromJsonAsync<List<NotificationDto>>();

        // Assert
        markResponse.IsSuccessStatusCode.Should().BeTrue();
        notifications!.Single(n => n.Id == notificationId).IsRead.Should().BeTrue();
    }
}