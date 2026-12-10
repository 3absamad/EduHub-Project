using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
/// <summary>Handles course reviews and announcements pages.</summary>
/// <param name="api">The API client.</param>
public sealed class CourseCommunityController(ApiClient api):Controller
{
    /// <summary>Displays reviews and rating summary for a course.</summary>
    [HttpGet] public async Task<IActionResult> Reviews(int courseId,int page=1){var r=await api.GetReviewsAsync(courseId,page);ViewBag.CourseId=courseId;ViewBag.Error=r.Error;return View(r.Data);}
    /// <summary>Submits a student review for a course.</summary>
    [Authorize(Roles="Student"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int courseId,int ratingValue,string comment){var r=await api.CreateReviewAsync(courseId,ratingValue,comment);TempData[r.Ok?"Success":"Error"]=r.Ok?"Review submitted.":r.Error;return RedirectToAction(nameof(Reviews),new{courseId});}
    /// <summary>Displays announcements for a course.</summary>
    [Authorize, HttpGet] public async Task<IActionResult> Announcements(int courseId){var r=await api.GetAnnouncementsAsync(courseId);ViewBag.CourseId=courseId;ViewBag.Error=r.Error;return View(r.Data);}
    /// <summary>Publishes a new course announcement.</summary>
    [Authorize(Roles="Instructor,Admin"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAnnouncement(int courseId,string title,string message){var r=await api.CreateAnnouncementAsync(courseId,title,message);TempData[r.Ok?"Success":"Error"]=r.Ok?"Announcement published.":r.Error;return RedirectToAction(nameof(Announcements),new{courseId});}
}
