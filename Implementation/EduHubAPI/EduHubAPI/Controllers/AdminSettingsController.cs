using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages platform-wide settings. Admin only.
/// </summary>
[ApiController]
[Route("api/admin/settings")]
[Authorize(Roles = "Admin")]
public class AdminSettingsController : ControllerBase
{
    private readonly ISettingsService _settings;

    /// <summary>Initializes a new instance of the controller.</summary>
    /// <param name="settings">The platform settings service.</param>
    public AdminSettingsController(ISettingsService settings)
    {
        _settings = settings;
    }

    /// <summary>
    /// Gets all platform settings.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var settings = await _settings.GetAllAsync(ct);
        return Ok(settings);
    }

    /// <summary>
    /// Updates a single platform setting's value.
    /// </summary>
    [HttpPut("{key}")]
    public async Task<IActionResult> Update(string key, [FromBody] string value, CancellationToken ct)
    {
        var result = await _settings.UpdateAsync(key, value, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
