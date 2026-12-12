
/// <summary>Contains authentication and refresh-token information returned after login or registration.</summary>
/// <param name="Token">The access token.</param>
/// <param name="ExpiresAtUtc">The access-token expiration time in UTC.</param>
/// <param name="RefreshToken">The refresh token.</param>
/// <param name="RefreshTokenExpiresAtUtc">The refresh-token expiration time in UTC.</param>
/// <param name="UserId">The authenticated user identifier.</param>
/// <param name="Email">The authenticated user's email address.</param>
/// <param name="FullName">The authenticated user's display name.</param>
/// <param name="Roles">The roles assigned to the authenticated user.</param>
public record AuthResponse(string Token, DateTime ExpiresAtUtc,
                           string RefreshToken, DateTime RefreshTokenExpiresAtUtc,
                           int UserId, string Email, string FullName, IReadOnlyList<string> Roles);
