using EduHub.Application.Auth;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Registration, login, token refresh and logout.
    /// </summary>
    /// <param name="auth">The authentication service.</param>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService auth, IGoogleAuthService googleAuth) : ControllerBase
    {

        /// <summary>
        /// Logs in and returns an access token and refresh token
        /// </summary>
        [HttpPost("login", Name = "LoginUser")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var result = await auth.LoginAsync(request, ct);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        /// <summary>
        /// Signs in with a Google ID token (Google Identity Services "credential"). New emails become Students.
        /// </summary>
        [HttpPost("google", Name = "GoogleLogin")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
        public async Task<IActionResult> Google([FromBody] GoogleLoginRequest request, CancellationToken ct)
        {
            var result = await googleAuth.LoginAsync(request, ct);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        /// <summary>
        /// Register a new user. Returns the JWT and refresh token if successful.
        /// </summary>
        [HttpPost("register", Name = "RegisterUser")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            var result = await auth.RegisterAsync(request, ct);
            return result.IsSuccess ? StatusCode(201, result.Value) : result.ToProblem();
        }

        /// <summary>
        /// xchanges a refresh token for a new pair. The old refresh token is revoked.
        /// </summary>
        [HttpPost("refresh", Name = "RefreshToken")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken ct)
        {
            var result = await auth.RefreshAsync(request, ct);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        /// <summary>
        /// Logs out the current user and invalidates the refresh token.
        /// </summary>
        [HttpPost("logout", Name = "Logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout(RefreshTokenRequest request, CancellationToken ct)
        {
            var result = await auth.LogoutAsync(request, ct);
            return result.IsSuccess ? Ok() : result.ToProblem();
        }

        /// <summary>
        /// Returns the current user's ID, email and roles. Requires a valid access token.
        /// </summary>
        [HttpGet("me", Name = "Me"), Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Me() => Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
        });
    }
}
