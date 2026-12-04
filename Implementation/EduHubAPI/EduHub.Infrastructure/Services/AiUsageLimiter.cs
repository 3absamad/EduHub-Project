using EduHub.Application.Abstractions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAiUsageLimiter"/>. Allows up to
/// <see cref="DailyLimit"/> calls per user per feature per day, tracked via <see cref="AiUsageLog"/>.
/// </summary>
public class AiUsageLimiter : IAiUsageLimiter
{
    private const int DailyLimit = 20;
    private readonly AppDbContext _db;

    public AiUsageLimiter(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<bool> TryConsumeAsync(int? userId, string feature, CancellationToken ct = default)
    {
        var todayStart = DateTime.UtcNow.Date;

        var usedToday = await _db.AiUsageLogs
            .Where(l => l.UserId == userId && l.Feature == feature && l.CreatedAt >= todayStart)
            .CountAsync(ct);

        if (usedToday >= DailyLimit)
            return false;

        _db.AiUsageLogs.Add(new AiUsageLog
        {
            UserId = userId,
            Feature = feature,
            Tokens = 0,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);
        return true;
    }
}