using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Auth
{
    /// <summary>Provides user registration, authentication, token refresh, and logout operations.</summary>
    public interface IAuthService
    {
        /// <summary>Registers a new user account.</summary>
        Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct);
        /// <summary>Authenticates a user with credentials.</summary>
        Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
        /// <summary>Refreshes an access token.</summary>
        Task<Result<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken ct);
        /// <summary>Logs out a user by revoking a refresh token.</summary>
        Task<Result> LogoutAsync(RefreshTokenRequest request, CancellationToken ct);
    }
}
