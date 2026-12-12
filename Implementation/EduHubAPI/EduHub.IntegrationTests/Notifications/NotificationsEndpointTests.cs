using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Auth;
using EduHub.Application.Common;
using EduHub.Application.Notifications;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using EduHub.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.IntegrationTests.Notifications;

/// <summary>Integration tests for the notifications API endpoints.</summary>
public class NotificationsEndpointTests : IClassFixture<CustomWebAppFactory>
{
    private readonly CustomWebAppFactory _factory;

    /// <summary>Initializes a new instance of <see cref="NotificationsEndpointTests"/>.</summary>
    /// <param name="factory">The test web application factory.</param>
    public NotificationsEndpointTests(CustomWebAppFactory factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Creates a brand-new user with a unique id/email, avoiding collisions with any
    /// users the app's startup seeders may have already inserted.
    /// </summary>
    private static async Task<User> CreateUserAsync(AppDbContext db)
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var user = new User { UserName = $"user_{unique}", Email = $"{unique}@test.com", FirstName = "User", LastName = unique };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    /// <summary>
    /// Creates an HttpClient that sends a real JWT for the given user, so it passes
    /// the [Authorize] check on the notifications endpoints.
    /// </summary>
    private HttpClient CreateAuthenticatedClient(User user)
    {
        using var scope = _factory.Services.CreateScope();
        var tokens = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var accessToken = tokens.CreateToken(user, new List<string>());

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    /// <summary>Verifies that GET /api/notifications returns only the authenticated user's notifications.</summary>
    [Fact]
    public async Task GetMine_ReturnsOnlyTheRequestedUsersNotifications()
    {
        // Arrange: create two fresh users (ids assigned by the database) and their notifications.
        User userA, userB;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            userA = await CreateUserAsync(db);
            userB = await CreateUserAsync(db);

            db.Notifications.AddRange(
                new Notification { UserId = userA.Id, Title = "Mine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
                new Notification { UserId = userB.Id, Title = "NotMine", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }

        var client = CreateAuthenticatedClient(userA);

        // Act
        var response = await client.GetAsync("/api/notifications");
        var result = await response.Content.ReadFromJsonAsync<PagedList<NotificationDto>>();

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        result!.Items.Should().ContainSingle();
        result.Items[0].Title.Should().Be("Mine");
    }

    /// <summary>Verifies that marking a notification as read updates its state in subsequent queries.</summary>
    [Fact]
    public async Task MarkAsRead_ThenGetMine_ReflectsAsRead()
    {
        User user;
        int notificationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            user = await CreateUserAsync(db);

            var notification = new Notification { UserId = user.Id, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow };
            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
            notificationId = notification.Id;
        }

        var client = CreateAuthenticatedClient(user);

        // Act
        var markResponse = await client.PostAsync($"/api/notifications/{notificationId}/read", content: null);
        var getResponse = await client.GetAsync("/api/notifications");
        var result = await getResponse.Content.ReadFromJsonAsync<PagedList<NotificationDto>>();

        // Assert
        markResponse.IsSuccessStatusCode.Should().BeTrue();
        result!.Items.Single(n => n.Id == notificationId).IsRead.Should().BeTrue();
    }

    /// <summary>Verifies that the unread count endpoint returns only unread notifications.</summary>
    [Fact]
    public async Task GetUnreadCount_ReturnsCorrectCount()
    {
        User user;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            user = await CreateUserAsync(db);

            db.Notifications.AddRange(
                new Notification { UserId = user.Id, Title = "A", Message = "msg", Type = "General", IsRead = false, CreatedAt = DateTime.UtcNow },
                new Notification { UserId = user.Id, Title = "B", Message = "msg", Type = "General", IsRead = true, CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }

        var client = CreateAuthenticatedClient(user);

        // Act
        var response = await client.GetAsync("/api/notifications/unread-count");
        var json = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        json!["unreadCount"].Should().Be(1);
    }
}