
using System.Security.Claims;
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace EduHub.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User =>
            _httpContextAccessor.HttpContext?.User;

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

        public string? Role =>
            User?.FindFirstValue(ClaimTypes.Role);

        public bool IsAdmin =>
            User?.IsInRole("Admin") ?? false;
    }
}
