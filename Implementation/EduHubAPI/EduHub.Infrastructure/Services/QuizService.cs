
using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.QuizDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Manages quiz creation, editing, retrieval, and submissions.</summary>
/// <param name="unitOfWork">The unit-of-work instance.</param>
/// <param name="currentUser">The current-user service.</param>
/// <param name="enrollmentAccess">The enrollment access service.</param>
public sealed class QuizService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IEnrollmentAccess enrollmentAccess)
    : EduHub.Application.Services.IQuizService
{
    private int? UserId => currentUser.UserId;

    /// <inheritdoc />
    public async Task<Result<QuizResponse>> CreateAsync(CreateQuizRequest request, CancellationToken ct = default)
    {
        if (!UserId.HasValue)
            return Result<QuizResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.PassingScore is < 0 or > 100 ||
            request.Questions is null ||
            request.Questions.Count == 0)
            return Result<QuizResponse>.Fail(ErrorType.Validation, "Quiz title, valid passing score, and at least one question are required.");

        var lesson = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Id == request.LessonId)
            .Select(l => new { l.Id, l.Module.Course.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (lesson is null)
            return Result<QuizResponse>.Fail(ErrorType.NotFound, "Lesson not found.");

        if (lesson.InstructorId != UserId && !currentUser.IsAdmin)
            return Result<QuizResponse>.Fail(ErrorType.Forbidden, "Only the course owner can manage this quiz.");

        if (!ValidQuestions(request.Questions))
            return Result<QuizResponse>.Fail(ErrorType.Validation, "Every question needs at least two options and exactly one correct option.");

        var quiz = new Quiz
        {
            LessonId = request.LessonId,
            Title = request.Title.Trim(),
            PassingScore = request.PassingScore,
            TimeLimitMinutes = request.TimeLimitMinutes,
            IsPublished = true,
            Questions = request.Questions.Select(q => new Question
            {
                QuestionText = q.QuestionText.Trim(),
                QuestionType = q.QuestionType,
                Points = q.Points,
                Options = q.Options.Select(o => new QuestionOption
                {
                    OptionText = o.OptionText.Trim(),
                    IsCorrect = o.IsCorrect
                }).ToList()
            }).ToList()
        };

        await unitOfWork.Repository<Quiz>().AddAsync(quiz, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<QuizResponse>.Success(ToResponse(quiz, true));
    }

    /// <inheritdoc />
    public async Task<Result<QuizResponse>> UpdateAsync(int id, UpdateQuizRequest request, CancellationToken ct = default)
    {
        var quiz = await unitOfWork.Repository<Quiz>().Query()
            .Include(q => q.Questions).ThenInclude(q => q.Options)
            .Include(q => q.Lesson).ThenInclude(l => l.Module).ThenInclude(m => m.Course)
            .FirstOrDefaultAsync(q => q.Id == id, ct);

        if (quiz is null)
            return Result<QuizResponse>.Fail(ErrorType.NotFound, "Quiz not found.");

        if (quiz.Lesson.Module.Course.InstructorId != UserId && !currentUser.IsAdmin)
            return Result<QuizResponse>.Fail(ErrorType.Forbidden, "Only the course owner can manage this quiz.");

        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.PassingScore is < 0 or > 100 ||
            request.Questions is null ||
            request.Questions.Count == 0 ||
            !ValidQuestions(request.Questions))
            return Result<QuizResponse>.Fail(ErrorType.Validation, "Invalid quiz data. Every question needs at least two options and exactly one correct option.");

        if (await unitOfWork.Repository<QuizAttempt>().Query().AnyAsync(a => a.QuizId == id, ct))
            return Result<QuizResponse>.Fail(ErrorType.Conflict, "A quiz with submitted attempts cannot be edited.");

        quiz.Title = request.Title.Trim();
        quiz.PassingScore = request.PassingScore;
        quiz.TimeLimitMinutes = request.TimeLimitMinutes;
        quiz.Questions.Clear();

        foreach (var q in request.Questions)
        {
            quiz.Questions.Add(new Question
            {
                QuestionText = q.QuestionText.Trim(),
                QuestionType = q.QuestionType,
                Points = q.Points,
                Options = q.Options.Select(o => new QuestionOption
                {
                    OptionText = o.OptionText.Trim(),
                    IsCorrect = o.IsCorrect
                }).ToList()
            });
        }

        unitOfWork.Repository<Quiz>().Update(quiz);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<QuizResponse>.Success(ToResponse(quiz, true));
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var quiz = await unitOfWork.Repository<Quiz>().Query()
            .Include(q => q.Lesson).ThenInclude(l => l.Module).ThenInclude(m => m.Course)
            .FirstOrDefaultAsync(q => q.Id == id, ct);

        if (quiz is null)
            return Result.Fail(ErrorType.NotFound, "Quiz not found.");

        if (quiz.Lesson.Module.Course.InstructorId != UserId && !currentUser.IsAdmin)
            return Result.Fail(ErrorType.Forbidden, "Only the course owner can manage this quiz.");

        if (await unitOfWork.Repository<QuizAttempt>().Query().AnyAsync(a => a.QuizId == id, ct))
            return Result.Fail(ErrorType.Conflict, "A quiz with attempts cannot be deleted.");

        unitOfWork.Repository<Quiz>().Remove(quiz);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result<QuizResponse>> GetByLessonForInstructorAsync(int lessonId, CancellationToken ct = default)
    {
        if (!UserId.HasValue)
            return Result<QuizResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        var lesson = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Id == lessonId)
            .Select(l => new { l.Id, l.Module.Course.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (lesson is null)
            return Result<QuizResponse>.Fail(ErrorType.NotFound, "Lesson not found.");

        if (lesson.InstructorId != UserId && !currentUser.IsAdmin)
            return Result<QuizResponse>.Fail(ErrorType.Forbidden, "Only the course owner can manage this quiz.");

        var quiz = await unitOfWork.Repository<Quiz>().Query()
            .Include(q => q.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.LessonId == lessonId, ct);

        if (quiz is null)
            return Result<QuizResponse>.Fail(ErrorType.NotFound, "No quiz exists for this lesson.");

        return Result<QuizResponse>.Success(ToResponse(quiz, true));
    }

    /// <inheritdoc />
    public async Task<Result<QuizResponse>> GetForStudentAsync(int id, CancellationToken ct = default)
    {
        if (!UserId.HasValue)
            return Result<QuizResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        var quiz = await unitOfWork.Repository<Quiz>().Query()
            .Include(q => q.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id && q.IsPublished, ct);

        if (quiz is null)
            return Result<QuizResponse>.Fail(ErrorType.NotFound, "Published quiz not found.");

        var courseId = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Id == quiz.LessonId)
            .Select(l => l.Module.CourseId)
            .FirstAsync(ct);

        if (!await enrollmentAccess.IsEnrolledStudentAsync(UserId.Value, courseId, ct))
            return Result<QuizResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");

        return Result<QuizResponse>.Success(ToResponse(quiz, false));
    }

    /// <inheritdoc />
    public async Task<Result<QuizResultResponse>> SubmitAsync(int id, SubmitQuizRequest request, CancellationToken ct = default)
    {
        if (!UserId.HasValue)
            return Result<QuizResultResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");

        var quiz = await unitOfWork.Repository<Quiz>().Query()
            .Include(q => q.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id && q.IsPublished, ct);

        if (quiz is null)
            return Result<QuizResultResponse>.Fail(ErrorType.NotFound, "Published quiz not found.");

        var courseId = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Id == quiz.LessonId)
            .Select(l => l.Module.CourseId)
            .FirstAsync(ct);

        if (!await unitOfWork.Repository<Enrollment>().Query()
            .AnyAsync(e => e.StudentId == UserId && e.CourseId == courseId, ct))
            return Result<QuizResultResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");

        if (request.Answers is null || request.Answers.Count != quiz.Questions.Count)
            return Result<QuizResultResponse>.Fail(ErrorType.Validation, "All quiz questions must be answered.");

        if (request.Answers.Select(a => a.QuestionId).Distinct().Count() != quiz.Questions.Count)
            return Result<QuizResultResponse>.Fail(ErrorType.Validation, "Each question must have exactly one answer.");

        foreach (var answer in request.Answers)
        {
            if (!quiz.Questions.Any(q =>
                q.Id == answer.QuestionId &&
                q.Options.Any(o => o.OptionId == answer.SelectedOptionId)))
                return Result<QuizResultResponse>.Fail(ErrorType.Validation, "An answer contains an invalid question or option.");
        }

        var total = quiz.Questions.Sum(q => q.Points);

        var earned = quiz.Questions.Sum(q =>
        {
            var a = request.Answers.First(x => x.QuestionId == q.Id);
            return q.Options.Any(o => o.OptionId == a.SelectedOptionId && o.IsCorrect)
                ? q.Points
                : 0;
        });

        var score = total == 0
            ? 0
            : (int)Math.Round((decimal)earned / total * 100, MidpointRounding.AwayFromZero);

        var attempt = new QuizAttempt
        {
            QuizId = id,
            StudentId = UserId.Value,
            AttemptDate = DateTime.UtcNow,
            Score = score,
            IsPassed = score >= quiz.PassingScore,
            StudentAnswers = request.Answers.Select(a => new StudentAnswer
            {
                QuestionId = a.QuestionId,
                SelectedOptionId = a.SelectedOptionId
            }).ToList()
        };

        await unitOfWork.Repository<QuizAttempt>().AddAsync(attempt, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<QuizResultResponse>.Success(
            new(attempt.Id, id, score, total, attempt.IsPassed, attempt.AttemptDate));
    }

    private static bool ValidQuestions(List<QuestionRequest> questions) =>
        questions.All(q =>
            !string.IsNullOrWhiteSpace(q.QuestionText) &&
            q.Points > 0 &&
            q.Options is { Count: >= 2 } &&
            q.Options.Count(o => o.IsCorrect) == 1 &&
            q.Options.All(o => !string.IsNullOrWhiteSpace(o.OptionText)));

    private static QuizResponse ToResponse(Quiz q, bool includeCorrect) =>
        new(
            q.Id,
            q.LessonId,
            q.Title,
            q.PassingScore,
            q.TimeLimitMinutes,
            q.IsPublished,
            q.Questions.Select(x => new QuizQuestionResponse(
                x.Id,
                x.QuestionText,
                x.QuestionType,
                x.Points,
                x.Options.Select(o => new QuizOptionResponse(o.OptionId, o.OptionText, includeCorrect ? o.IsCorrect : null)).ToList()))
                .ToList());
}
