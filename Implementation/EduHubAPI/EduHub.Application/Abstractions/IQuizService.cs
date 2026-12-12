
using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages quizzes and quiz submissions.
    /// </summary>
    public interface IQuizService
    {
        /// <summary>Creates a quiz for a lesson.</summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="dto">The quiz data.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The created quiz identifier.</returns>
        Task<int> CreateQuizAsync(int lessonId, CreateQuizDto dto, CancellationToken ct = default);

        /// <summary>Updates an existing quiz.</summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="dto">The updated quiz data.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task UpdateQuizAsync(int quizId, CreateQuizDto dto, CancellationToken ct = default);

        /// <summary>Deletes an existing quiz.</summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        Task DeleteQuizAsync(int quizId, CancellationToken ct = default);

        /// <summary>Gets a quiz in the format intended for a student.</summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The student-facing quiz.</returns>
        Task<QuizForStudentDto> GetQuizAsync(int quizId, CancellationToken ct = default);

        /// <summary>Submits answers for a quiz.</summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="dto">The submitted answers.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The quiz result.</returns>
        Task<QuizResultDto> SubmitAsync(int quizId, SubmitQuizDto dto, CancellationToken ct = default);
    }
}
