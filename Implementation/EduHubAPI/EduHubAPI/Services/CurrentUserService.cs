using System.Security.Claims;
using EduHub.Application.Abstractions;
using EduHub.Domain.Constants;

namespace EduHubAPI.Services;

/// <summary>Resolves the authenticated user's identity and role from the current <see cref="HttpContext"/>.</summary>
public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    /// <inheritdoc />
    public int? UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            var rawId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("sub");
            return int.TryParse(rawId, out var id) ? id : null;
        }
    }

    /// <inheritdoc />
    public string? Role
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            return user?.FindFirstValue(ClaimTypes.Role) ?? user?.FindFirstValue("role");
        }
    }

    /// <inheritdoc />
    public bool IsAdmin
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            if (user is null)
                return false;

            return user.IsInRole(Roles.Admin)
                || string.Equals(Role, Roles.Admin, StringComparison.OrdinalIgnoreCase);
        }
    }
}
