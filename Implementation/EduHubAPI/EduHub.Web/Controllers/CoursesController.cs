using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles course browsing, details, and instructor course builder actions.</summary>
/// <param name="api">The API client.</param>
public class CoursesController(ApiClient api) : Controller
{
    /// <summary>Displays the filtered and paginated course catalog.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        int? categoryId,
        int? level,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        int page = 1)
    {
        var coursesTask = api.SearchCoursesAsync(search, categoryId, level, minPrice, maxPrice, sortBy, page, 12);
        var categoriesTask = api.CategoriesAsync();
        await Task.WhenAll(coursesTask, categoriesTask);

        return View(new CoursesCatalogViewModel
        {
            Courses = coursesTask.Result,
            Categories = categoriesTask.Result.Ok ? categoriesTask.Result.Data ?? [] : [],
            Search = search,
            CategoryId = categoryId,
            Level = level,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            SortBy = sortBy,
            Page = Math.Max(1, page)
        });
    }

    /// <summary>Displays detailed information, curriculum, and enrollment actions for a course.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var courseRes = await api.CourseDetailsAsync(id);
        EnrollmentStatusItem? status = null;
        if (courseRes.Ok && User.Identity?.IsAuthenticated == true && User.IsInRole("Student"))
        {
            var statusRes = await api.EnrollmentStatusAsync(id);
            if (statusRes.Ok) status = statusRes.Data;
        }

        return View(new CourseDetailsViewModel
        {
            Course = courseRes,
            EnrollmentStatus = status
        });
    }

    /// <summary>Displays courses owned by the current instructor.</summary>
    [Authorize(Roles = "Instructor")]
    [HttpGet]
    public async Task<IActionResult> Mine() => View(await api.MyCoursesAsync());

    /// <summary>Displays the create course form.</summary>
    [Authorize(Roles = "Instructor")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var cats = await api.CategoriesAsync();
        return View("Form", new CourseFormViewModel { Categories = cats.Ok ? cats.Data ?? [] : [] });
    }

    /// <summary>Creates a new course in Draft status.</summary>
    [Authorize(Roles = "Instructor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            var cats = await api.CategoriesAsync();
            vm.Categories = cats.Ok ? cats.Data ?? [] : [];
            return View("Form", vm);
        }

        var res = await api.CreateCourseAsync(vm.Title, vm.Description, vm.Price, vm.Level, vm.SubCategoryId, vm.ThumbnailUrl);
        if (!res.Ok)
        {
            ModelState.AddModelError(string.Empty, res.Error ?? "Failed to create course.");
            var cats = await api.CategoriesAsync();
            vm.Categories = cats.Ok ? cats.Data ?? [] : [];
            return View("Form", vm);
        }

        TempData["Success"] = "Course created in Draft status. Add sections and lessons, then submit for approval.";
        return RedirectToAction(nameof(Manage), new { id = res.Data!.Id });
    }

    /// <summary>Displays the edit form for an existing course.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var courseTask = api.CourseDetailsAsync(id);
        var catsTask = api.CategoriesAsync();
        await Task.WhenAll(courseTask, catsTask);

        if (!courseTask.Result.Ok || courseTask.Result.Data is null)
        {
            TempData["Error"] = courseTask.Result.Error ?? "Course not found.";
            return RedirectToAction(nameof(Mine));
        }

        var c = courseTask.Result.Data;
        return View("Form", new CourseFormViewModel
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Price = c.Price,
            Level = c.Level,
            SubCategoryId = c.SubCategoryId,
            ThumbnailUrl = c.ThumbnailUrl,
            Categories = catsTask.Result.Ok ? catsTask.Result.Data ?? [] : []
        });
    }

    /// <summary>Updates an existing course's details.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseFormViewModel vm)
    {
        vm.Id = id;
        if (!ModelState.IsValid)
        {
            var cats = await api.CategoriesAsync();
            vm.Categories = cats.Ok ? cats.Data ?? [] : [];
            return View("Form", vm);
        }

        var res = await api.UpdateCourseAsync(id, vm.Title, vm.Description, vm.Price, vm.Level, vm.SubCategoryId, vm.ThumbnailUrl);
        if (!res.Ok)
        {
            ModelState.AddModelError(string.Empty, res.Error ?? "Failed to update course.");
            var cats = await api.CategoriesAsync();
            vm.Categories = cats.Ok ? cats.Data ?? [] : [];
            return View("Form", vm);
        }

        TempData["Success"] = "Course updated.";
        return RedirectToAction(nameof(Manage), new { id });
    }

    /// <summary>Displays the curriculum builder for a course.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpGet]
    public async Task<IActionResult> Manage(int id)
    {
        var res = await api.CourseDetailsAsync(id);
        if (!res.Ok || res.Data is null)
        {
            TempData["Error"] = res.Error ?? "Course not found.";
            return RedirectToAction(nameof(Mine));
        }

        return View(res.Data);
    }

    /// <summary>Submits a course for administrator approval.</summary>
    [Authorize(Roles = "Instructor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int id)
    {
        var res = await api.SubmitCourseAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Course submitted for admin approval!"
            : res.Error ?? "Could not submit course.";
        return RedirectToAction(nameof(Manage), new { id });
    }

    /// <summary>Deletes a course.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await api.DeleteCourseAsync(id);
        if (!res.Ok)
        {
            TempData["Error"] = res.Error ?? "Could not delete course.";
            return RedirectToAction(nameof(Manage), new { id });
        }

        TempData["Success"] = "Course deleted.";
        return RedirectToAction(nameof(Mine));
    }

    // ── Sections ──────────────────────────────────────────────────────────────
    /// <summary>Adds a new section to a course.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSection(int courseId, string title)
    {
        var res = await api.CreateSectionAsync(courseId, title);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Section added." : res.Error ?? "Failed to add section.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Updates a course section.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSection(int courseId, int sectionId, string title, int orderIndex)
    {
        var res = await api.UpdateSectionAsync(sectionId, title, orderIndex);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Section updated." : res.Error ?? "Failed to update section.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Moves a section up or down in course order.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveSection(int courseId, int sectionId, int direction)
    {
        var courseRes = await api.CourseDetailsAsync(courseId);
        if (!courseRes.Ok || courseRes.Data is null)
            return RedirectToAction(nameof(Manage), new { id = courseId });

        var ids = courseRes.Data.Sections.OrderBy(s => s.OrderIndex).Select(s => s.Id).ToList();
        var idx = ids.IndexOf(sectionId);
        var target = idx + direction;
        if (idx >= 0 && target >= 0 && target < ids.Count)
        {
            (ids[idx], ids[target]) = (ids[target], ids[idx]);
            var res = await api.ReorderSectionsAsync(courseId, ids);
            if (!res.Ok) TempData["Error"] = res.Error;
        }
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Deletes a section from a course.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSection(int courseId, int sectionId)
    {
        var res = await api.DeleteSectionAsync(sectionId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Section deleted." : res.Error ?? "Failed to delete section.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    // ── Lessons ───────────────────────────────────────────────────────────────
    /// <summary>Adds a new lesson to a section.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLesson(
        int courseId,
        int sectionId,
        string title,
        string contentType,
        int durationInMinutes,
        string? contentText,
        string? transcriptText,
        bool isPreview)
    {
        var res = await api.CreateLessonAsync(sectionId, title, contentType, durationInMinutes, contentText, transcriptText, isPreview);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Lesson added." : res.Error ?? "Failed to add lesson.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Updates an existing lesson.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLesson(
        int courseId,
        int lessonId,
        string title,
        string contentType,
        int durationInMinutes,
        int orderIndex,
        string? contentText,
        string? transcriptText,
        bool isPreview)
    {
        var res = await api.UpdateLessonAsync(lessonId, title, contentType, durationInMinutes, orderIndex, contentText, transcriptText, isPreview);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Lesson updated." : res.Error ?? "Failed to update lesson.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Moves a lesson up or down within its section.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveLesson(int courseId, int sectionId, int lessonId, int direction)
    {
        var courseRes = await api.CourseDetailsAsync(courseId);
        var section = courseRes.Data?.Sections.FirstOrDefault(s => s.Id == sectionId);
        if (section is null)
            return RedirectToAction(nameof(Manage), new { id = courseId });

        var ids = section.Lessons.OrderBy(l => l.OrderIndex).Select(l => l.Id).ToList();
        var idx = ids.IndexOf(lessonId);
        var target = idx + direction;
        if (idx >= 0 && target >= 0 && target < ids.Count)
        {
            (ids[idx], ids[target]) = (ids[target], ids[idx]);
            var res = await api.ReorderLessonsAsync(sectionId, ids);
            if (!res.Ok) TempData["Error"] = res.Error;
        }
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }

    /// <summary>Deletes a lesson from a section.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLesson(int courseId, int lessonId)
    {
        var res = await api.DeleteLessonAsync(lessonId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Lesson deleted." : res.Error ?? "Failed to delete lesson.";
        return RedirectToAction(nameof(Manage), new { id = courseId });
    }
}
