using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace EduHubAPI.Common;

/// <summary>
/// Configuration options for API rate limiting policies.
/// </summary>
public sealed class RateLimitSettings
{
    /// <summary>
    /// Gets or sets the maximum number of requests permitted per minute for authentication endpoints.
    /// </summary>
    public int AuthPermitLimit { get; set; } = 10;

    /// <summary>
    /// Gets or sets the maximum number of support-chat questions permitted per minute per client IP.
    /// Higher than <see cref="AuthPermitLimit"/> because the web app calls the API on behalf of every visitor,
    /// so all chat users share one IP and the strict login limit made the chatbot go silent after 10 questions.
    /// </summary>
    public int SupportPermitLimit { get; set; } = 60;
}

/// <summary>
/// Dependency injection extension methods for registering rate limiting policies.
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>
    /// Policy name applied to authentication endpoints.
    /// </summary>
    public const string AuthPolicy = "auth";

    /// <summary>
    /// Policy name applied to the anonymous support-chat endpoint.
    /// </summary>
    public const string SupportPolicy = "support";

    /// <summary>
    /// Configures rate limiting options and policies on the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddOptions<RateLimitSettings>().BindConfiguration("RateLimiting");
        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>().Configure<IOptions<RateLimitSettings>>((o, s) =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.AddPolicy(AuthPolicy, ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = s.Value.AuthPermitLimit, Window = TimeSpan.FromMinutes(1) }));
            o.AddPolicy(SupportPolicy, ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = s.Value.SupportPermitLimit, Window = TimeSpan.FromMinutes(1) }));
            o.OnRejected = (ctx, _) =>
            {
                if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                    ctx.HttpContext.Response.Headers.RetryAfter = ((int)retry.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                return ValueTask.CompletedTask;
            };
        });
        return services;
    }
}
