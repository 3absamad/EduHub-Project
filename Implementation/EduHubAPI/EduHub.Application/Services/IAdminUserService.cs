using EduHub.Application.Common;
using EduHub.Application.Dtos.AdminDtos;

namespace EduHub.Application.Services;

/// <summary>Manages platform user accounts for admins.</summary>
public interface IAdminUserService
{
    /// <summary>Searches and paginates users, optionally filtered by text, role, and active status.</summary>
    Task<PagedList<UserListItemDto>> SearchAsync(
        string? search, string? role, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default);

    /// <summary>Retrieves full details of a single user.</summary>
    Task<Result<UserDetailDto>> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Activates or deactivates a user account. Deactivating revokes all of that user's
    /// refresh tokens. Rejects disabling the acting admin or the last active admin.
    /// </summary>
    Task<Result> SetStatusAsync(int id, bool isActive, int currentUserId, CancellationToken ct = default);
}