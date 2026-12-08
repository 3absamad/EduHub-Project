using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    public interface INoteService
    {
        Task<IEnumerable<NoteDto>> GetMyNotesAsync(
            int lessonId,
            CancellationToken ct = default);

        Task<NoteDto> AddNoteAsync(
            int lessonId,
            string content,
            CancellationToken ct = default);

        Task UpdateNoteAsync(
            int noteId,
            string content,
            CancellationToken ct = default);

        Task DeleteNoteAsync(
            int noteId,
            CancellationToken ct = default);
    }
}
