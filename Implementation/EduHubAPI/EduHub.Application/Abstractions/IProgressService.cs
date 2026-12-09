
namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Tracks lesson completion and course progress for students.
    /// </summary>
    public interface IProgressService
    {
        /// <summary>Gets the current user's completion percentage for a course.</summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The course progress percentage.</returns>
        Task<decimal> GetCourseProgressAsync(
            int courseId,
            CancellationToken ct = default);

        /// <summary>Marks a lesson as completed for the current user.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task MarkCompleteAsync(
            int lessonId,
            CancellationToken ct = default);
    }
}
