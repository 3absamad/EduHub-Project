namespace EduHub.Application.Abstractions;

/// <summary>
/// Provides information about the authenticated user for the current request.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Gets the authenticated user's identifier, when available.</summary>
    int? UserId { get; } 
    /// <summary>Gets the authenticated user's role, when available.</summary>
    string? Role { get; }
    /// <summary>Gets a value indicating whether the current user is an administrator.</summary>
    bool IsAdmin { get; }
}
