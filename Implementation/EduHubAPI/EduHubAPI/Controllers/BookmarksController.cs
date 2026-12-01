
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Handles student bookmark operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookmarksController : ControllerBase
    {
        private readonly IBookmarkService _bookmarkService;

        /// <summary>
        /// Initializes the bookmarks controller.
        /// </summary>
        public BookmarksController(IBookmarkService bookmarkService)
        {
            _bookmarkService = bookmarkService;
        }

        /// <summary>
        /// Gets all bookmarks for the current student.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMyBookmarks(
            CancellationToken ct)
        {
            var bookmarks = await _bookmarkService.GetMyBookmarksAsync(ct);

            return Ok(bookmarks);
        }

        /// <summary>
        /// Adds a lesson to the student's bookmarks.
        /// </summary>
        [HttpPost("{lessonId}")]
        public async Task<IActionResult> AddBookmark(
            int lessonId,
            CancellationToken ct)
        {
            try
            {
                await _bookmarkService.AddBookmarkAsync(lessonId, ct);

                return Ok(new
                {
                    Message = "Bookmark added successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { ex.Message });
            }
        }

        /// <summary>
        /// Removes a lesson from the student's bookmarks.
        /// </summary>
        [HttpDelete("{lessonId}")]
        public async Task<IActionResult> RemoveBookmark(
            int lessonId,
            CancellationToken ct)
        {
            try
            {
                await _bookmarkService.RemoveBookmarkAsync(lessonId, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { ex.Message });
            }
        }
    }
}
