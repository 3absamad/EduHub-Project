using EduHub.Application.Abstractions;
using EduHub.Application.Ai;
using EduHub.Application.Common;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAiAssistantService"/>. Answers a student's
/// question using only the course's own lesson content (grounded answers), subject to
/// <see cref="IAiUsageLimiter"/>.
/// </summary>
public class AiAssistantService : IAiAssistantService
{
    private readonly AppDbContext _db;
    private readonly IAiClient _ai;
    private readonly IAiUsageLimiter _limiter;

    public AiAssistantService(AppDbContext db, IAiClient ai, IAiUsageLimiter limiter)
    {
        _db = db;
        _ai = ai;
        _limiter = limiter;
    }

    /// <inheritdoc />
    public async Task<Result<AiAnswerDto>> AskAsync(int courseId, int? userId, string question, CancellationToken ct = default)
    {
        var courseExists = await _db.Courses.AnyAsync(c => c.Id == courseId, ct);
        if (!courseExists)
            return Result<AiAnswerDto>.Fail(ErrorType.NotFound, "Course was not found.");

        if (!await _limiter.TryConsumeAsync(userId, "assistant", ct))
            return Result<AiAnswerDto>.Fail(ErrorType.RateLimited, "Daily AI usage limit reached. Please try again tomorrow.");

        // Ground the answer in the course's own lesson content (transcript or written content).
        var materials = await _db.Lessons
            .Where(l => l.Module.CourseId == courseId)
            .Select(l => l.TranscriptText ?? l.ContentText)
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Take(10)
            .ToListAsync(ct);

        if (materials.Count == 0)
        {
            return Result<AiAnswerDto>.Success(new AiAnswerDto(
                "The available course materials do not provide enough information to answer this question.",
                IsAiGenerated: true));
        }

        var context = string.Join("\n---\n", materials);
        const string systemPrompt = "Answer the student's question using ONLY the provided course materials. " +
            "If the answer is not contained in the materials, say the materials do not provide enough information.";
        var prompt = $"Course materials:\n{context}\n\nQuestion: {question}";

        var answer = await _ai.CompleteAsync(systemPrompt, prompt, ct);

        return Result<AiAnswerDto>.Success(new AiAnswerDto(answer, IsAiGenerated: true));
    }
}