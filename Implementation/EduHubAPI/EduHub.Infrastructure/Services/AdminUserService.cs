using EduHub.Application.Common;
using EduHub.Application.Dtos.AdminDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAdminUserService"/>.
/// </summary>
public class AdminUserService : IAdminUserService
{
    private readonly AppDbContext _db;

    /// <summary>Initializes the admin user service.</summary>
    /// <param name="db">The application database context.</param>
    public AdminUserService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<PagedList<UserListItemDto>> SearchAsync(
        string? search, string? role, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _db.Users.AsNoTracking().Include(u => u.UserRoles).ThenInclude(ur => ur.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u =>
                u.Email!.Contains(term) || u.FirstName.Contains(term) || u.LastName.Contains(term));
        }

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name == role));

        var totalCount = await query.CountAsync(ct);

        var users = await query
            .OrderBy(u => u.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = users
            .Select(u => new UserListItemDto(
                u.Id,
                u.Email ?? string.Empty,
                u.FullName,
                u.IsActive,
                u.UserRoles.Select(ur => ur.Role.Name!).ToList()))
            .ToList();

        return new PagedList<UserListItemDto>(items, page, pageSize, totalCount);
    }

    /// <inheritdoc />
    public async Task<Result<UserDetailDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

        if (user is null)
            return Result<UserDetailDto>.Fail(Errors.Admin.UserNotFound);

        var dto = new UserDetailDto(
            user.Id, user.Email ?? string.Empty, user.FullName, user.IsActive, user.CreatedAt,
            user.UserRoles.Select(ur => ur.Role.Name!).ToList());

        return Result<UserDetailDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result> SetStatusAsync(int id, bool isActive, int currentUserId, CancellationToken ct = default)
    {
        var user = await _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

        if (user is null)
            return Result.Fail(Errors.Admin.UserNotFound);

        if (!isActive)
        {
            if (id == currentUserId)
                return Result.Fail(Errors.Admin.CannotDisableSelf);

            var isTargetAdmin = user.UserRoles.Any(ur => ur.Role.Name == Roles.Admin);
            if (isTargetAdmin)
            {
                var activeAdminCount = await _db.Users
                    .Where(u => u.IsActive && u.UserRoles.Any(ur => ur.Role.Name == Roles.Admin))
                    .CountAsync(ct);

                if (activeAdminCount <= 1)
                    return Result.Fail(Errors.Admin.CannotDisableLastAdmin);
            }
        }

        user.IsActive = isActive;

        if (!isActive)
        {
            var tokens = await _db.RefreshTokens
                .Where(t => t.UserId == id && t.RevokedAt == null)
                .ToListAsync(ct);

            foreach (var token in tokens)
                token.RevokedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
