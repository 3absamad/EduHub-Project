using EduHub.Application.Dtos.LearningDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Manages lesson notes for the current student.</summary>
/// <param name="learningService">The learning service.</param>
[ApiController]
[Route("api/notes")]
[Authorize(Roles = "Student")]
public class NotesController(ILearningService learningService) : ControllerBase
{
    /// <summary>Gets notes for a lesson.</summary>
    [HttpGet("lessons/{lessonId}")]
    public async Task<IActionResult> GetByLesson(int lessonId, CancellationToken ct) { var result = await learningService.GetNotesAsync(lessonId, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    /// <summary>Creates a lesson note.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(NoteRequest request, CancellationToken ct) { var result = await learningService.AddNoteAsync(request, ct); return result.IsSuccess ? CreatedAtAction(nameof(GetByLesson), new { lessonId = request.LessonId }, result.Value) : result.ToProblem(); }
    /// <summary>Updates a lesson note.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NoteRequest request, CancellationToken ct) { var result = await learningService.UpdateNoteAsync(id, request, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    /// <summary>Deletes a lesson note.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { var result = await learningService.DeleteNoteAsync(id, ct); return result.IsSuccess ? NoContent() : result.ToProblem(); }
}
