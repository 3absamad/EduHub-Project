using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
public sealed class CourseCommunityController(ApiClient api):Controller
{
    [HttpGet] public async Task<IActionResult> Reviews(int courseId,int page=1){var r=await api.GetReviewsAsync(courseId,page);ViewBag.CourseId=courseId;ViewBag.Error=r.Error;return View(r.Data);}
    [Authorize(Roles="Student"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int courseId,int ratingValue,string comment){var r=await api.CreateReviewAsync(courseId,ratingValue,comment);TempData[r.Ok?"Success":"Error"]=r.Ok?"Review submitted.":r.Error;return RedirectToAction(nameof(Reviews),new{courseId});}
    [Authorize, HttpGet] public async Task<IActionResult> Announcements(int courseId){var r=await api.GetAnnouncementsAsync(courseId);ViewBag.CourseId=courseId;ViewBag.Error=r.Error;return View(r.Data);}
    [Authorize(Roles="Instructor,Admin"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAnnouncement(int courseId,string title,string message){var r=await api.CreateAnnouncementAsync(courseId,title,message);TempData[r.Ok?"Success":"Error"]=r.Ok?"Announcement published.":r.Error;return RedirectToAction(nameof(Announcements),new{courseId});}
}
