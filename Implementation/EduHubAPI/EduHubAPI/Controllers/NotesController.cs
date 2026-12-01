
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Handles student notes operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        /// <summary>
        /// Initializes the notes controller.
        /// </summary>
        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        /// <summary>
        /// Gets the current student's notes for a lesson.
        /// </summary>
        [HttpGet("lesson/{lessonId}")]
        public async Task<IActionResult> GetMyNotes(
            int lessonId,
            CancellationToken ct)
        {
            var notes = await _noteService.GetMyNotesAsync(lessonId, ct);

            return Ok(notes);
        }

        /// <summary>
        /// Creates a new note.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddNote(
            [FromBody] CreateNoteRequest request,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest("Note content cannot be empty.");
            }

            try
            {
                var note = await _noteService.AddNoteAsync(
                    request.LessonId,
                    request.Content,
                    ct);

                return Ok(note);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing note.
        /// </summary>
        [HttpPut("{noteId}")]
        public async Task<IActionResult> UpdateNote(
            int noteId,
            [FromBody] UpdateNoteRequest request,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest("Note content cannot be empty.");
            }

            try
            {
                await _noteService.UpdateNoteAsync(
                    noteId,
                    request.Content,
                    ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        /// <summary>
        /// Deletes an existing note.
        /// </summary>
        [HttpDelete("{noteId}")]
        public async Task<IActionResult> DeleteNote(
            int noteId,
            CancellationToken ct)
        {
            try
            {
                await _noteService.DeleteNoteAsync(noteId, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }

    /// <summary>
    /// Represents the data required to create a note.
    /// </summary>
    public class CreateNoteRequest
    {
        /// <summary>
        /// Gets or sets the lesson ID.
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the note content.
        /// </summary>
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents the data required to update a note.
    /// </summary>
    public class UpdateNoteRequest
    {
        /// <summary>
        /// Gets or sets the note content.
        /// </summary>
        public string Content { get; set; } = string.Empty;
    }
}
