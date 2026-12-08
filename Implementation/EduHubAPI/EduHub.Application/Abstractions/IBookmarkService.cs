using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    public interface IBookmarkService
    {
        Task<IEnumerable<BookmarkDto>> GetMyBookmarksAsync(
            CancellationToken ct = default);

        Task AddBookmarkAsync(
            int lessonId,
            CancellationToken ct = default);

        Task RemoveBookmarkAsync(
            int lessonId,
            CancellationToken ct = default);
    }
}
