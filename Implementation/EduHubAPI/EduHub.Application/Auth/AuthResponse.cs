
public record AuthResponse(string Token, DateTime ExpiresAtUtc,
                           string RefreshToken, DateTime RefreshTokenExpiresAtUtc,
                           int UserId, string Email, string FullName, IReadOnlyList<string> Roles);
