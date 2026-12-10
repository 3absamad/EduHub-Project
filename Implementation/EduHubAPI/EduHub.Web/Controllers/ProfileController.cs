using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
/// <summary>Handles user profile viewing, editing, and password changes.</summary>
/// <param name="api">The API client.</param>
[Authorize]
public sealed class ProfileController(ApiClient api):Controller
{
    /// <summary>Displays the current user's profile page.</summary>
    [HttpGet] public async Task<IActionResult> Index(){var r=await api.GetProfileAsync();ViewBag.Error=r.Error;return View(r.Data);}
    /// <summary>Updates the current user's profile details.</summary>
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Update(string firstName,string lastName,string? bio,string? profilePictureUrl,string? educationLevel,string? qualifications){var r=await api.UpdateProfileAsync(new{firstName,lastName,bio,profilePictureUrl,educationLevel,qualifications});TempData[r.Ok?"Success":"Error"]=r.Ok?"Profile updated successfully.":r.Error;return RedirectToAction(nameof(Index));}
    /// <summary>Changes the current user's password.</summary>
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ChangePassword(string currentPassword,string newPassword){var r=await api.ChangePasswordAsync(currentPassword,newPassword);TempData[r.Ok?"Success":"Error"]=r.Ok?"Password changed successfully.":r.Error;return RedirectToAction(nameof(Index));}
}
