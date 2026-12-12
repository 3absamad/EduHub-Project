namespace EduHub.Application.Auth;

/// <summary>Signs users in (or up) with a Google account.</summary>
public interface IGoogleAuthService
{
    /// <summary>
    /// Verifies a Google ID token and returns the platform tokens for the matching user.
    /// A new Student account is created the first time an email signs in.
    /// </summary>
    /// <param name="request">The request holding the Google ID token.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    Task<Result<AuthResponse>> LoginAsync(GoogleLoginRequest request, CancellationToken ct);
}
