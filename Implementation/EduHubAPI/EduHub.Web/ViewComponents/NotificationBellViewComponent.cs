using EduHub.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHub.Web.ViewComponents;

public sealed class NotificationBellViewComponent(ApiClient api) : ViewComponent
{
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