using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages the current user's lesson bookmarks.
    /// </summary>
    public interface IBookmarkService
    {
        /// <summary>Gets all bookmarks belonging to the current user.</summary>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The current user's bookmarks.</returns>
        Task<IEnumerable<BookmarkDto>> GetMyBookmarksAsync(
            CancellationToken ct = default);

        /// <summary>Adds a lesson to the current user's bookmarks.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task AddBookmarkAsync(
            int lessonId,
            CancellationToken ct = default);

        /// <summary>Removes a lesson from the current user's bookmarks.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task RemoveBookmarkAsync(
            int lessonId,
            CancellationToken ct = default);
    }
}
