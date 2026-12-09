using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
[Authorize(Roles="Instructor,Admin")]
public sealed class VideosController(ApiClient api):Controller
{
    [HttpGet] public IActionResult Upload(int lessonId)=>View(lessonId);
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Upload(int lessonId,IFormFile file)
    {
        if(file is null||file.Length==0){ModelState.AddModelError("file","Select a video file.");return View(lessonId);}
        var result=await api.UploadLessonVideoAsync(lessonId,file);
        if(!result.Ok){ModelState.AddModelError(string.Empty,result.Error??"Upload failed.");return View(lessonId);}
        TempData["Success"]="Video uploaded successfully.";return RedirectToAction("Upload",new{lessonId});
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int lessonId)
    {
        var result=await api.DeleteLessonVideoAsync(lessonId);
        TempData[result.Ok?"Success":"Error"]=result.Ok?"Video deleted successfully.":result.Error;return RedirectToAction("Upload",new{lessonId});
    }
}
