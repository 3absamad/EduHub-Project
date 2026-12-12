using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages platform user accounts. Admin only.
/// </summary>
[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly IAdminUserService _users;

    /// <summary>Initializes a new instance of the controller.</summary>
    /// <param name="users">The administrative user service.</param>
    public AdminUsersController(IAdminUserService users)
    {
        _users = users;
    }

    /// <summary>
    /// Searches and paginates platform users, optionally filtered by text, role, and active status.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? search, [FromQuery] string? role, [FromQuery] bool? isActive,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _users.SearchAsync(search, role, isActive, page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets full details of a single user.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await _users.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Activates or deactivates a user account.
    /// </summary>
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, [FromBody] bool isActive, CancellationToken ct)
    {
        var currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(currentUserIdClaim, out var currentUserId))
            return Unauthorized();

        var result = await _users.SetStatusAsync(id, isActive, currentUserId, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
