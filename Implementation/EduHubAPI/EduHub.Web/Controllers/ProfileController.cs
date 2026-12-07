using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
[Authorize]
public sealed class ProfileController(ApiClient api):Controller
{
    [HttpGet] public async Task<IActionResult> Index(){var r=await api.GetProfileAsync();ViewBag.Error=r.Error;return View(r.Data);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Update(string firstName,string lastName,string? bio,string? profilePictureUrl,string? educationLevel,string? qualifications){var r=await api.UpdateProfileAsync(new{firstName,lastName,bio,profilePictureUrl,educationLevel,qualifications});TempData[r.Ok?"Success":"Error"]=r.Ok?"Profile updated successfully.":r.Error;return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ChangePassword(string currentPassword,string newPassword){var r=await api.ChangePasswordAsync(currentPassword,newPassword);TempData[r.Ok?"Success":"Error"]=r.Ok?"Password changed successfully.":r.Error;return RedirectToAction(nameof(Index));}
}
