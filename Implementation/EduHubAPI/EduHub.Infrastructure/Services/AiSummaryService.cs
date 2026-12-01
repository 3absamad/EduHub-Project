using EduHub.Application.Abstractions;
using EduHub.Application.Ai;
using EduHub.Application.Common;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="IAiSummaryService"/>. Summarizes a lesson's
/// transcript via <see cref="IAiClient"/>, subject to <see cref="IAiUsageLimiter"/>.
/// </summary>
public class AiSummaryService : IAiSummaryService
{
    private readonly AppDbContext _db;
    private readonly IAiClient _ai;
    private readonly IAiUsageLimiter _limiter;

    public AiSummaryService(AppDbContext db, IAiClient ai, IAiUsageLimiter limiter)
    {
        _db = db;
        _ai = ai;
        _limiter = limiter;
    }

    /// <inheritdoc />
    public async Task<Result<AiSummaryDto>> SummarizeAsync(int lessonId, int? userId, CancellationToken ct = default)
    {
        var lesson = await _db.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId, ct);
        if (lesson is null)
            return Result<AiSummaryDto>.Fail(ErrorType.NotFound, "Lesson was not found.");

        if (string.IsNullOrWhiteSpace(lesson.TranscriptText))
            return Result<AiSummaryDto>.Fail(ErrorType.Unprocessable, "This lesson has no transcript to summarize yet.");

        if (!await _limiter.TryConsumeAsync(userId, "summary", ct))
            return Result<AiSummaryDto>.Fail(ErrorType.RateLimited, "Daily AI usage limit reached. Please try again tomorrow.");

        const string systemPrompt = "Summarize the lesson transcript in 3-5 concise bullet points covering the main ideas only.";
        var summary = await _ai.CompleteAsync(systemPrompt, lesson.TranscriptText, ct);

        return Result<AiSummaryDto>.Success(new AiSummaryDto(lessonId, summary, IsAiGenerated: true));
    }
}