using EduHub.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHub.Web.ViewComponents;

/// <summary>Displays the current user's unread notification count.</summary>
/// <param name="api">The API client.</param>
public sealed class NotificationBellViewComponent(ApiClient api) : ViewComponent
{
    /// <summary>Loads the unread notification count for the current user.</summary>
    /// <returns>The view component result.</returns>
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userIdText = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdText is null || !int.TryParse(userIdText, out var userId))
            return Content(string.Empty);

        var result = await api.GetUnreadCountAsync(userId);
        var count = 0;
        if (result.Ok && result.Data is System.Text.Json.JsonElement json && json.TryGetProperty("unreadCount", out var c))
            count = c.GetInt32();

        return View(count);
    }
}
