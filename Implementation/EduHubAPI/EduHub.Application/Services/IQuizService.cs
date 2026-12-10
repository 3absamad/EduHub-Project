using EduHub.Application.Common;
using EduHub.Application.Dtos.QuizDtos;

namespace EduHub.Application.Services;

public interface IQuizService
{
    Task<Result<QuizResponse>> CreateAsync(CreateQuizRequest request, CancellationToken ct = default);
    Task<Result<QuizResponse>> UpdateAsync(int id, UpdateQuizRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result<QuizResponse>> GetByLessonForInstructorAsync(int lessonId, CancellationToken ct = default);
    Task<Result<QuizResponse>> GetForStudentAsync(int id, CancellationToken ct = default);
    Task<Result<QuizResultResponse>> SubmitAsync(int id, SubmitQuizRequest request, CancellationToken ct = default);
}
