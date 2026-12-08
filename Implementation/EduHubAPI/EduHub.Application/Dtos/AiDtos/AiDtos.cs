namespace EduHub.Application.Dtos.AiDtos;

public sealed record LessonSummaryResponse(int LessonId, string Summary, IReadOnlyList<string> KeyPoints, DateTime GeneratedAt, bool IsAiGenerated = true);
public sealed record AskRequest(string Question);
public sealed record AskSource(string Title, string Excerpt);
public sealed record AskResponse(string Answer, bool Grounded, IReadOnlyList<AskSource> Sources, bool IsAiGenerated = true);
public sealed record AiUsageResponse(int Used, int Limit, int Remaining);
public sealed record SupportDocumentRequest(string Title, string Content, bool IsApproved = true);
public sealed record SupportDocumentResponse(int Id, string Title, string Content, bool IsApproved, DateTime UpdatedAt);