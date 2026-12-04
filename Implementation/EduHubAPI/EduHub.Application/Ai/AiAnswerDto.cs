namespace EduHub.Application.Ai;

/// <summary>
/// Request payload for asking the AI learning assistant a question about a course.
/// </summary>
public record AskAssistantRequest(string Question);

/// <summary>
/// AI-generated answer, grounded in the course's own materials.
/// </summary>
public record AiAnswerDto(string Answer, bool IsAiGenerated);