namespace EduHub.Application.Abstractions;

/// <summary>
/// Enforces a daily usage limit per user for each AI feature
/// (e.g. lesson summary, learning assistant), and logs each consumed call.
/// </summary>
public interface IAiUsageLimiter
{
    /// <summary>
    /// Checks whether the user still has quota left for the given feature today,
    /// and if so, records the usage.
    /// </summary>
    /// <param name="userId">The user id, or null for an anonymous caller.</param>
    /// <param name="feature">A short feature name, e.g. "summary", "assistant", "support".</param>
    /// <returns>True if the call is allowed and was recorded; false if the daily limit was reached.</returns>
    Task<bool> TryConsumeAsync(int? userId, string feature, CancellationToken ct = default);
}