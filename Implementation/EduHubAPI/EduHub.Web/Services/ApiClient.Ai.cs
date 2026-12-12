namespace EduHub.Web.Services;

/// <summary>AI-generated lesson summary.</summary>
public sealed record AiSummary(int LessonId, string Summary, List<string> KeyPoints, DateTime GeneratedAt, bool IsAiGenerated);
/// <summary>Source used to support an AI answer.</summary>
public sealed record AiSource(string Title, string Excerpt);
/// <summary>AI-generated answer and its supporting sources.</summary>
public sealed record AiAnswer(string Answer, bool Grounded, List<AiSource> Sources, bool IsAiGenerated);

/// <summary>Daily AI usage of the current user.</summary>
public sealed record AiUsage(int Used, int Limit, int Remaining);

public sealed partial class ApiClient
{
    /// <summary>Generates an AI summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param>
    public Task<ApiResult<AiSummary>> SummarizeLessonAsync(int lessonId) =>
        Send<AiSummary>(HttpMethod.Post, $"api/ai/lessons/{lessonId}/summary", withToken: true);

    /// <summary>Asks a question about a course.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="question">The question to submit.</param>
    public Task<ApiResult<AiAnswer>> AskCourseAsync(int courseId, string question) =>
        Send<AiAnswer>(HttpMethod.Post, $"api/ai/courses/{courseId}/ask", new { question }, withToken: true);

    /// <summary>Gets the current user's AI usage for today.</summary>
    public Task<ApiResult<AiUsage>> AiUsageAsync() =>
        Send<AiUsage>(HttpMethod.Get, "api/ai/usage", withToken: true);

    /// <summary>Submits a support question.</summary>
    /// <param name="question">The support question.</param>
    public Task<ApiResult<AiAnswer>> SupportAskAsync(string question) =>
        Send<AiAnswer>(HttpMethod.Post, "api/support/ask", new { question });
}
