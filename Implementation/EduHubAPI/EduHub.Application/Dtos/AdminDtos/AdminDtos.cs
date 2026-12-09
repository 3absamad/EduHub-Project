namespace EduHub.Application.Dtos.AdminDtos;

/// <summary>A user row in the admin user list.</summary>
/// <param name="Id">The user identifier.</param><param name="Email">The user's email.</param><param name="FullName">The user's display name.</param><param name="IsActive">Whether the account is active.</param><param name="Roles">The user's roles.</param>
public record UserListItemDto(int Id, string Email, string FullName, bool IsActive, IReadOnlyList<string> Roles);

/// <summary>Full details of a single user for the admin view.</summary>
/// <param name="Id">The user identifier.</param><param name="Email">The user's email.</param><param name="FullName">The user's display name.</param><param name="IsActive">Whether the account is active.</param><param name="CreatedAt">When the account was created.</param><param name="Roles">The user's roles.</param>
public record UserDetailDto(int Id, string Email, string FullName, bool IsActive, DateTime CreatedAt, IReadOnlyList<string> Roles);

/// <summary>Data required to activate or deactivate a user account.</summary>
/// <param name="IsActive">The desired account status.</param>
public record UpdateUserStatusDto(bool IsActive);

/// <summary>A platform setting returned to the client.</summary>
/// <param name="Key">The setting key.</param><param name="Value">The setting value.</param><param name="Description">The optional setting description.</param>
public record PlatformSettingDto(string Key, string Value, string? Description);

/// <summary>Data required to update a platform setting's value.</summary>
/// <param name="Value">The new setting value.</param>
public record UpdateSettingDto(string Value);
