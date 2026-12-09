using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages notes created by the current user for lessons.
    /// </summary>
    public interface INoteService
    {
        /// <summary>Gets the current user's notes for a lesson.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The notes associated with the lesson.</returns>
        Task<IEnumerable<NoteDto>> GetMyNotesAsync(
            int lessonId,
            CancellationToken ct = default);

        /// <summary>Adds a note to a lesson.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="content">The note content.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The created note.</returns>
        Task<NoteDto> AddNoteAsync(
            int lessonId,
            string content,
            CancellationToken ct = default);

        /// <summary>Updates an existing note.</summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="content">The updated note content.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task UpdateNoteAsync(
            int noteId,
            string content,
            CancellationToken ct = default);

        /// <summary>Deletes an existing note.</summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task DeleteNoteAsync(
            int noteId,
            CancellationToken ct = default);
    }
}
