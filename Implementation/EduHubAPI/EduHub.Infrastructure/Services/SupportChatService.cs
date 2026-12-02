using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="ISupportChatService"/>. Answers general platform
/// questions using only admin-approved <c>SupportDocument</c> entries as context (grounded answers).
/// </summary>
public class SupportChatService : ISupportChatService
{
    private readonly AppDbContext _db;
    private readonly IAiClient _ai;
    private readonly IAiUsageLimiter _limiter;

    public SupportChatService(AppDbContext db, IAiClient ai, IAiUsageLimiter limiter)
    {
        _db = db;
        _ai = ai;
        _limiter = limiter;
    }

    /// <inheritdoc />
    public async Task<Result<string>> AskAsync(int? userId, string question, CancellationToken ct = default)
    {
        if (!await _limiter.TryConsumeAsync(userId, "support", ct))
            return Result<string>.Fail(ErrorType.RateLimited, "Daily AI usage limit reached. Please try again tomorrow.");

        var documents = await _db.SupportDocuments
            .Where(d => d.IsApproved)
            .Select(d => d.Title + ": " + d.Content)
            .Take(15)
            .ToListAsync(ct);

        if (documents.Count == 0)
        {
            return Result<string>.Success(
                "The available support materials do not provide enough information to answer this question.");
        }

        var context = string.Join("\n---\n", documents);
        const string systemPrompt = "Answer the user's support question about the platform using ONLY the " +
            "provided support documents. If the answer is not contained in them, say the support materials " +
            "do not provide enough information to answer this question.";
        var prompt = $"Support documents:\n{context}\n\nQuestion: {question}";

        var answer = await _ai.CompleteAsync(systemPrompt, prompt, ct);

        return Result<string>.Success(answer);
    }
}