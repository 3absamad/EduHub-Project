using EduHub.Application.Dtos.QuizDtos;
using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles student quiz attempts and instructor quiz management.</summary>
/// <param name="api">The API client.</param>
[Authorize]
public sealed class QuizzesController(ApiClient api) : Controller
{
    /// <summary>Displays a quiz for an enrolled student to take.</summary>
    [Authorize(Roles = "Student")]
    [HttpGet]
    public async Task<IActionResult> Take(int id, int? courseId = null)
    {
        var res = await api.GetQuizForStudentAsync(id);
        return View(new TakeQuizViewModel
        {
            Quiz = res.Ok ? res.Data : null,
            CourseId = courseId,
            Error = res.Ok ? null : res.Error ?? "Could not load quiz."
        });
    }

    /// <summary>Submits a student's answers for a quiz and displays the graded result.</summary>
    [Authorize(Roles = "Student")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int id, int? courseId, Dictionary<int, int>? answers)
    {
        var quizRes = await api.GetQuizForStudentAsync(id);
        if (!quizRes.Ok || quizRes.Data is null)
        {
            return View("Take", new TakeQuizViewModel
            {
                CourseId = courseId,
                Error = quizRes.Error ?? "Could not load quiz."
            });
        }

        var selected = (answers ?? [])
            .Select(kvp => new StudentAnswerRequest(kvp.Key, kvp.Value))
            .ToList();

        var submitRes = await api.SubmitQuizAsync(id, new SubmitQuizRequest(selected));
        return View("Take", new TakeQuizViewModel
        {
            Quiz = quizRes.Data,
            CourseId = courseId,
            Result = submitRes.Ok ? submitRes.Data : null,
            Error = submitRes.Ok ? null : submitRes.Error ?? "Could not submit quiz."
        });
    }

    /// <summary>Displays the instructor quiz builder for a lesson.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpGet]
    public async Task<IActionResult> Manage(int lessonId, int courseId)
    {
        var res = await api.GetQuizByLessonAsync(lessonId);
        if (res.Ok && res.Data is not null)
        {
            var q = res.Data;
            return View(new ManageQuizViewModel
            {
                LessonId = lessonId,
                CourseId = courseId,
                QuizId = q.Id,
                Title = q.Title,
                PassingScore = q.PassingScore,
                TimeLimitMinutes = q.TimeLimitMinutes,
                Questions = q.Questions.Select(question =>
                {
                    var idx = question.Options.ToList().FindIndex(o => o.IsCorrect == true);
                    return new ManageQuizQuestionModel
                    {
                        QuestionText = question.QuestionText,
                        QuestionType = question.QuestionType,
                        Points = question.Points,
                        Options = question.Options.Select(o => o.OptionText).ToList(),
                        CorrectOptionIndex = idx >= 0 ? idx : 0
                    };
                }).ToList()
            });
        }

        if (res.Status != 404)
        {
            return View(new ManageQuizViewModel
            {
                LessonId = lessonId,
                CourseId = courseId,
                Error = res.Error ?? "Could not load quiz.",
                Questions = [new ManageQuizQuestionModel()]
            });
        }

        return View(new ManageQuizViewModel
        {
            LessonId = lessonId,
            CourseId = courseId,
            Questions = [new ManageQuizQuestionModel()]
        });
    }

    /// <summary>Creates or updates a lesson quiz.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ManageQuizViewModel vm)
    {
        var questions = (vm.Questions ?? [])
            .Where(q => !string.IsNullOrWhiteSpace(q.QuestionText))
            .Select(q =>
            {
                var nonEmptyOptions = new List<QuestionOptionRequest>();
                for (var i = 0; i < q.Options.Count; i++)
                {
                    var text = q.Options[i]?.Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        nonEmptyOptions.Add(new QuestionOptionRequest(text, i == q.CorrectOptionIndex));
                    }
                }

                // Ensure at least one correct option if the selected index happened to be blank
                if (nonEmptyOptions.Count > 0 && !nonEmptyOptions.Any(o => o.IsCorrect))
                {
                    nonEmptyOptions[0] = nonEmptyOptions[0] with { IsCorrect = true };
                }

                return new QuestionRequest(
                    q.QuestionText.Trim(),
                    string.IsNullOrWhiteSpace(q.QuestionType) ? "MultipleChoice" : q.QuestionType,
                    q.Points > 0 ? q.Points : 1,
                    nonEmptyOptions);
            })
            .ToList();

        if (string.IsNullOrWhiteSpace(vm.Title) || questions.Count == 0 || questions.Any(q => q.Options.Count < 2))
        {
            vm.Error = "Provide a quiz title and at least one question with at least two non-empty options.";
            if (vm.Questions.Count == 0) vm.Questions.Add(new ManageQuizQuestionModel());
            return View("Manage", vm);
        }

        var res = vm.QuizId.HasValue
            ? await api.UpdateQuizAsync(vm.QuizId.Value, new UpdateQuizRequest(vm.Title.Trim(), vm.PassingScore, vm.TimeLimitMinutes, questions))
            : await api.CreateQuizAsync(new CreateQuizRequest(vm.LessonId, vm.Title.Trim(), vm.PassingScore, vm.TimeLimitMinutes, questions));

        if (!res.Ok)
        {
            vm.Error = res.Error ?? "Could not save quiz.";
            return View("Manage", vm);
        }

        TempData["Success"] = vm.QuizId.HasValue ? "Quiz updated." : "Quiz created.";
        return RedirectToAction(nameof(Manage), new { lessonId = vm.LessonId, courseId = vm.CourseId });
    }

    /// <summary>Deletes a lesson quiz.</summary>
    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int lessonId, int courseId)
    {
        var res = await api.DeleteQuizAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Quiz deleted."
            : res.Error ?? "Could not delete quiz.";
        return RedirectToAction("Manage", "Courses", new { id = courseId });
    }
}
