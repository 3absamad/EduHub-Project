using EduHub.Application.Common;
using EduHub.Application.Dtos.AdminDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="ISettingsService"/>.
/// </summary>
public class SettingsService : ISettingsService
{
    private static readonly string[] KnownKeys =
    [
        SettingKeys.AiDailyLimitPerUser,
        SettingKeys.ReviewMinProgressPercent,
        SettingKeys.MaxVideoSizeMb
    ];

    private readonly AppDbContext _db;

    /// <summary>Initializes a new instance of <see cref="SettingsService"/>.</summary>
    /// <param name="db">The application database context.</param>
    public SettingsService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlatformSettingDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.PlatformSettings.AsNoTracking()
            .Select(s => new PlatformSettingDto(s.Key, s.Value, s.Description))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Result> UpdateAsync(string key, string value, CancellationToken ct = default)
    {
        if (!KnownKeys.Contains(key))
            return Result.Fail(Errors.Admin.SettingNotFound);

        if (!double.TryParse(value, out var numericValue) || numericValue <= 0)
            return Result.Fail(Errors.Admin.InvalidSettingValue);

        var setting = await _db.PlatformSettings.FirstOrDefaultAsync(s => s.Key == key, ct);
        if (setting is null)
        {
            setting = new PlatformSetting { Key = key, Value = value };
            _db.PlatformSettings.Add(setting);
        }
        else
        {
            setting.Value = value;
        }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}