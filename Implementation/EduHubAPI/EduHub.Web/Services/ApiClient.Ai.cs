namespace EduHub.Web.Services;

public sealed record AiSummary(int LessonId, string Summary, List<string> KeyPoints, DateTime GeneratedAt, bool IsAiGenerated);
public sealed record AiSource(string Title, string Excerpt);
public sealed record AiAnswer(string Answer, bool Grounded, List<AiSource> Sources, bool IsAiGenerated);

public sealed partial class ApiClient
{
    public Task<ApiResult<AiSummary>> SummarizeLessonAsync(int lessonId) =>
        Send<AiSummary>(HttpMethod.Post, $"api/ai/lessons/{lessonId}/summary", withToken: true);

    public Task<ApiResult<AiAnswer>> AskCourseAsync(int courseId, string question) =>
        Send<AiAnswer>(HttpMethod.Post, $"api/ai/courses/{courseId}/ask", new { question }, withToken: true);

    public Task<ApiResult<AiAnswer>> SupportAskAsync(string question) =>
        Send<AiAnswer>(HttpMethod.Post, "api/support/ask", new { question });
}