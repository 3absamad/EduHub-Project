
using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    public interface IQuizService
    {
        Task<int> CreateQuizAsync(int lessonId, CreateQuizDto dto, CancellationToken ct = default);

        Task UpdateQuizAsync(int quizId, CreateQuizDto dto, CancellationToken ct = default);

        Task DeleteQuizAsync(int quizId, CancellationToken ct = default);

        Task<QuizForStudentDto> GetQuizAsync(int quizId, CancellationToken ct = default);

        Task<QuizResultDto> SubmitAsync(int quizId, SubmitQuizDto dto, CancellationToken ct = default);
    }
}
