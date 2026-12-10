using EduHub.Application.Common;
using EduHub.Application.Dtos.QuizDtos;

namespace EduHub.Application.Services;

/// <summary>Provides operations for managing and taking lesson quizzes.</summary>
public interface IQuizService
{
    /// <summary>Creates a new quiz for a lesson.</summary>
    Task<Result<QuizResponse>> CreateAsync(CreateQuizRequest request, CancellationToken ct = default);
    /// <summary>Updates an existing quiz that has no submitted attempts.</summary>
    Task<Result<QuizResponse>> UpdateAsync(int id, UpdateQuizRequest request, CancellationToken ct = default);
    /// <summary>Deletes a quiz that has no submitted attempts.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    /// <summary>Gets the quiz for a lesson with correct answer flags for an instructor or admin.</summary>
    Task<Result<QuizResponse>> GetByLessonForInstructorAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Gets a published quiz for an enrolled student without exposing correct answers.</summary>
    Task<Result<QuizResponse>> GetForStudentAsync(int id, CancellationToken ct = default);
    /// <summary>Evaluates and records a student's quiz submission.</summary>
    Task<Result<QuizResultResponse>> SubmitAsync(int id, SubmitQuizRequest request, CancellationToken ct = default);
}
