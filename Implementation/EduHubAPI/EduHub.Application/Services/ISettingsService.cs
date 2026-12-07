using EduHub.Application.Common;
using EduHub.Application.Dtos.AdminDtos;

namespace EduHub.Application.Services;

/// <summary>Manages platform-wide settings.</summary>
public interface ISettingsService
{
    /// <summary>Returns all platform settings.</summary>
    Task<IReadOnlyList<PlatformSettingDto>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Updates a setting's value. Only known keys are accepted, and the value must be a positive number.</summary>
    Task<Result> UpdateAsync(string key, string value, CancellationToken ct = default);
}