namespace EduHub.Application.Dtos.AdminDtos;

/// <summary>A user row in the admin user list.</summary>
public record UserListItemDto(int Id, string Email, string FullName, bool IsActive, IReadOnlyList<string> Roles);

/// <summary>Full details of a single user for the admin view.</summary>
public record UserDetailDto(int Id, string Email, string FullName, bool IsActive, DateTime CreatedAt, IReadOnlyList<string> Roles);

/// <summary>Data required to activate or deactivate a user account.</summary>
public record UpdateUserStatusDto(bool IsActive);

/// <summary>A platform setting returned to the client.</summary>
public record PlatformSettingDto(string Key, string Value, string? Description);

/// <summary>Data required to update a platform setting's value.</summary>
public record UpdateSettingDto(string Value);