using EduHub.Application.Dtos.LearningDtos;
using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles the student course player, progress tracking, lesson notes, and bookmarks.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Student")]
public sealed class LearningController(ApiClient api) : Controller
{
    /// <summary>Displays the interactive course learning page for an enrolled student.</summary>
    [HttpGet]
    public async Task<IActionResult> Course(int courseId, int? lessonId = null)
    {
        var courseTask = api.CourseDetailsAsync(courseId);
        var progressTask = api.GetCourseProgressAsync(courseId);
        var bookmarksTask = api.GetBookmarksAsync();

        await Task.WhenAll(courseTask, progressTask, bookmarksTask);

        var courseRes = courseTask.Result;
        if (!courseRes.Ok || courseRes.Data is null)
        {
            return View(new LearningCourseViewModel
            {
                Error = courseRes.Error ?? "Course not found."
            });
        }

        var progressRes = progressTask.Result;
        if (!progressRes.Ok || progressRes.Data is null)
        {
            return View(new LearningCourseViewModel
            {
                Course = courseRes.Data,
                Error = progressRes.Error ?? "You must be enrolled in this course to access lessons."
            });
        }

        var orderedLessons = courseRes.Data.Sections
            .OrderBy(s => s.OrderIndex)
            .SelectMany(s => s.Lessons.OrderBy(l => l.OrderIndex))
            .ToList();

        var completedIds = progressRes.Data.Completed.Select(c => c.LessonId).ToHashSet();
        var bookmarks = bookmarksTask.Result.Ok ? bookmarksTask.Result.Data ?? [] : [];
        var bookmarkedIds = bookmarks.Select(b => b.LessonId).ToHashSet();

        var currentLesson = lessonId.HasValue
            ? orderedLessons.FirstOrDefault(l => l.Id == lessonId.Value) ?? orderedLessons.FirstOrDefault()
            : orderedLessons.FirstOrDefault(l => !completedIds.Contains(l.Id)) ?? orderedLessons.FirstOrDefault();

        List<NoteResponse> notes = [];
        string? videoUrl = null;
        string? videoError = null;
        BookmarkResponse? currentBookmark = null;

        if (currentLesson is not null)
        {
            currentBookmark = bookmarks.FirstOrDefault(b => b.LessonId == currentLesson.Id);

            var notesTask = api.GetLessonNotesAsync(currentLesson.Id);
            Task<ApiResult<EduHub.Application.Dtos.P2Dtos.VideoStreamResponse>>? videoTask =
                currentLesson.HasVideo ? api.GetLessonVideoStreamAsync(currentLesson.Id) : null;

            if (videoTask is not null)
            {
                await Task.WhenAll(notesTask, videoTask);
                if (videoTask.Result.Ok && videoTask.Result.Data is not null)
                    videoUrl = videoTask.Result.Data.Url;
                else
                    videoError = videoTask.Result.Error ?? "Video stream unavailable.";
            }
            else
            {
                await notesTask;
            }

            if (notesTask.Result.Ok && notesTask.Result.Data is not null)
                notes = notesTask.Result.Data;
        }

        return View(new LearningCourseViewModel
        {
            Course = courseRes.Data,
            Progress = progressRes.Data,
            CurrentLesson = currentLesson,
            VideoUrl = videoUrl,
            VideoError = videoError,
            Notes = notes,
            CurrentBookmark = currentBookmark,
            CompletedLessonIds = completedIds,
            BookmarkedLessonIds = bookmarkedIds
        });
    }

    /// <summary>Marks a lesson as completed for the current student.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteLesson(int courseId, int lessonId)
    {
        var res = await api.MarkLessonCompleteAsync(lessonId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Lesson marked as completed!"
            : res.Error ?? "Could not mark lesson complete.";
        return RedirectToAction(nameof(Course), new { courseId, lessonId });
    }

    /// <summary>Adds a personal note to a lesson.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(int courseId, int lessonId, string content)
    {
        var res = await api.AddNoteAsync(lessonId, content);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Note saved."
            : res.Error ?? "Could not save note.";
        return RedirectToAction(nameof(Course), new { courseId, lessonId });
    }

    /// <summary>Updates an existing personal note on a lesson.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateNote(int courseId, int lessonId, int noteId, string content)
    {
        var res = await api.UpdateNoteAsync(noteId, lessonId, content);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Note updated."
            : res.Error ?? "Could not update note.";
        return RedirectToAction(nameof(Course), new { courseId, lessonId });
    }

    /// <summary>Deletes a personal note from a lesson.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(int courseId, int lessonId, int noteId)
    {
        var res = await api.DeleteNoteAsync(noteId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Note deleted."
            : res.Error ?? "Could not delete note.";
        return RedirectToAction(nameof(Course), new { courseId, lessonId });
    }

    /// <summary>Adds or removes a bookmark on a lesson.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBookmark(int courseId, int lessonId, int? bookmarkId)
    {
        if (bookmarkId.HasValue)
        {
            var res = await api.DeleteBookmarkAsync(bookmarkId.Value);
            TempData[res.Ok ? "Success" : "Error"] = res.Ok
                ? "Bookmark removed."
                : res.Error ?? "Could not remove bookmark.";
        }
        else
        {
            var res = await api.AddBookmarkAsync(lessonId);
            TempData[res.Ok ? "Success" : "Error"] = res.Ok
                ? "Lesson bookmarked."
                : res.Error ?? "Could not bookmark lesson.";
        }

        return RedirectToAction(nameof(Course), new { courseId, lessonId });
    }

    /// <summary>Displays all lessons bookmarked by the current student.</summary>
    [HttpGet]
    public async Task<IActionResult> Bookmarks()
    {
        var bookmarksRes = await api.GetBookmarksAsync();
        if (!bookmarksRes.Ok || bookmarksRes.Data is null)
        {
            return View(new BookmarksViewModel { Error = bookmarksRes.Error ?? "Could not load bookmarks." });
        }

        var lessonLookup = new Dictionary<int, (string LessonTitle, int CourseId, string CourseTitle)>();
        var enrollmentsRes = await api.MyEnrollmentsAsync();
        if (enrollmentsRes.Ok && enrollmentsRes.Data is not null)
        {
            var detailTasks = enrollmentsRes.Data
                .Select(e => api.CourseDetailsAsync(e.CourseId))
                .ToList();
            await Task.WhenAll(detailTasks);

            foreach (var dt in detailTasks)
            {
                if (!dt.Result.Ok || dt.Result.Data is null) continue;
                var c = dt.Result.Data;
                foreach (var l in c.Sections.SelectMany(s => s.Lessons))
                    lessonLookup[l.Id] = (l.Title, c.Id, c.Title);
            }
        }

        var items = bookmarksRes.Data.Select(b =>
        {
            var hasInfo = lessonLookup.TryGetValue(b.LessonId, out var info);
            return new BookmarkListItemView(
                b.Id,
                b.LessonId,
                hasInfo ? info.LessonTitle : $"Lesson #{b.LessonId}",
                hasInfo ? info.CourseId : null,
                hasInfo ? info.CourseTitle : null,
                b.CreatedAt);
        }).ToList();

        return View(new BookmarksViewModel { Items = items });
    }

    /// <summary>Removes a bookmark from the bookmarks list.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBookmark(int id)
    {
        var res = await api.DeleteBookmarkAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Bookmark removed."
            : res.Error ?? "Could not remove bookmark.";
        return RedirectToAction(nameof(Bookmarks));
    }
}
