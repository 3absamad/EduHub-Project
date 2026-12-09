
using System.Security.Claims;
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace EduHub.Infrastructure.Services
{
    /// <summary>Reads authenticated-user information from the current HTTP context.</summary>
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>Initializes the current-user service.</summary>
        /// <param name="httpContextAccessor">Provides access to the current HTTP context.</param>
        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User =>
            _httpContextAccessor.HttpContext?.User;

        /// <summary>Gets the authenticated user's identifier, when available.</summary>
        public int? UserId
        {
            get
            {
                var userId = User?.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                return int.TryParse(userId, out int id)
                    ? id
                    : null;
            }
        }

        /// <summary>Gets the authenticated user's role, when available.</summary>
        public string? Role =>
            User?.FindFirstValue(ClaimTypes.Role);

        /// <summary>Gets a value indicating whether the current user is an administrator.</summary>
        public bool IsAdmin =>
            User?.IsInRole("Admin") ?? false;
    }
}
