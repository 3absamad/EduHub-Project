using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHubAPI.Controllers;
[ApiController]
[Route("api/profile")]
[Authorize]
/// <summary>
/// Exposes endpoints for the signed-in user's profile and password.
/// </summary>
public sealed class ProfileController(IProfileService service):ControllerBase
{
    [HttpGet]
    /// <summary>
    /// Returns the current user's profile.
    /// </summary>
    public async Task<IActionResult> Get(CancellationToken ct){var r=await service.GetAsync(ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
    [HttpPut]
    /// <summary>
    /// Updates the current user's editable profile fields.
    /// </summary>
    public async Task<IActionResult> Update(UpdateProfileRequest request,CancellationToken ct){var r=await service.UpdateAsync(request,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
    [HttpPost("change-password")]
    /// <summary>
    /// Changes the current user's password.
    /// </summary>
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request,CancellationToken ct){var r=await service.ChangePasswordAsync(request,ct);return r.IsSuccess?NoContent():r.ToProblem();}
}
